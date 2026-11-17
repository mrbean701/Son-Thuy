# Tools/art/render_8dir.py
# G0 + G1 cua docs/art/DIRECTIONS.md §6.2
# Render ref 8 huong (yaw 0..315, buoc 45) tu mesh SonTinh_Body bang Blender Workbench (headless).
# Chay:  "D:/App/Blender/blender.exe" -b Art/3D/blend/sontinh_ai3d.clean.blend --python Tools/art/render_8dir.py -- --mode probe|all
import bpy, sys, os, math, time
from mathutils import Vector, Matrix

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
OUT  = os.path.join(ROOT, "Art", "Concepts", "ref", "8dir")
MESH_NAME = "SonTinh_Body"
YAWS = [0, 45, 90, 135, 180, 225, 270, 315]
TILTS = [25, 30, 35]
PITCH = 30.0
FILL = 0.85          # nhan vat chiem ~85% chieu cao khung
RES  = 1024

argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
MODE = "all"
if "--mode" in argv:
    MODE = argv[argv.index("--mode") + 1]

def log(*a):
    print("[8DIR]", *a, flush=True)

# ---------------------------------------------------------------- G0: clean
JUNK = {"Cube", "Camera", "FillLight", "KeyLight", "Light"}
def clean_scene():
    removed = []
    keep = []
    for ob in list(bpy.data.objects):
        if ob.name == "Cam" or ob.name == MESH_NAME:
            keep.append(ob.name); continue
        removed.append(f"{ob.name}({ob.type})")
        bpy.data.objects.remove(ob, do_unlink=True)
    for coll in list(bpy.data.collections):
        if not coll.objects and not coll.children:
            bpy.data.collections.remove(coll)
    bpy.ops.outliner.orphans_purge(do_local_ids=True, do_linked_ids=True, do_recursive=True)
    log("G0 removed:", ", ".join(removed) if removed else "(none)")
    log("G0 kept:", ", ".join(f"{o.name}({o.type})" for o in bpy.data.objects))
    return removed

clean_scene()
if MODE in ("skel", "spear", "spearprobe", "v2", "v2probe", "v3", "v3probe"):
    # t8: mode skel chi render lai khung xuong => KHONG ghi de blend
    # t9: mode spear/spearprobe dung blend .clean chi de doc, giao dung trong RAM => KHONG save
    # t10: mode v2/v2probe cung chi doc blend .clean => KHONG save (giu md5)
    # t11: mode v3/v3probe cung vay
    log(f"MODE={MODE}: giu nguyen blend, khong save")
else:
    bpy.ops.wm.save_as_mainfile(filepath=bpy.data.filepath)
    log("G0 saved clean blend:", bpy.data.filepath)

# ---------------------------------------------------------------- render setup
scene = bpy.context.scene
scene.render.engine = "BLENDER_WORKBENCH"
scene.render.resolution_x = RES
scene.render.resolution_y = RES
scene.render.resolution_percentage = 100
scene.render.film_transparent = True
scene.render.image_settings.file_format = "PNG"
scene.render.image_settings.color_mode = "RGBA"
scene.render.image_settings.color_depth = "8"
scene.display.render_aa = "8"
scene.view_settings.view_transform = "Standard"
sh = scene.display.shading
sh.light = "STUDIO"
sh.color_type = "SINGLE"
sh.single_color = (0.52, 0.54, 0.58)
sh.show_shadows = False
sh.show_cavity = True
sh.cavity_type = "BOTH"
sh.curvature_ridge_factor = 1.0
sh.curvature_valley_factor = 1.0
sh.show_object_outline = True
sh.object_outline_color = (0.05, 0.05, 0.06)
sh.show_specular_highlight = False
sh.background_type = "VIEWPORT"
sh.background_color = (0.0, 0.0, 0.0)

mesh = bpy.data.objects[MESH_NAME]
MW0 = mesh.matrix_world.copy()
verts = [MW0 @ v.co for v in mesh.data.vertices]
xs = [v.x for v in verts]; ys = [v.y for v in verts]; zs = [v.z for v in verts]
BB = dict(xmin=min(xs), xmax=max(xs), ymin=min(ys), ymax=max(ys), zmin=min(zs), zmax=max(zs))
H  = BB["zmax"] - BB["zmin"]
CX = (BB["xmin"] + BB["xmax"]) / 2.0
CY = (BB["ymin"] + BB["ymax"]) / 2.0
C  = Vector((CX, CY, 0.0))
log("bbox:", {k: round(v, 4) for k, v in BB.items()}, "H=", round(H, 4))
log("pivot center:", round(CX, 4), round(CY, 4))

def rz_about(yaw_deg):
    return Matrix.Translation(C) @ Matrix.Rotation(math.radians(yaw_deg), 4, "Z") @ Matrix.Translation(-C)

def apply_yaw(objs, yaw_deg, orig):
    for ob in objs:
        ob.matrix_world = rz_about(yaw_deg) @ orig[ob.name]
        bpy.context.view_layer.update()

# ---------------------------------------------------------------- camera
def make_camera(pitch_deg, ortho):
    cam_data = bpy.data.cameras.new("Cam8Dir")
    cam_data.type = "ORTHO"
    cam_data.ortho_scale = ortho
    cam_data.clip_start = 0.01
    cam_data.clip_end = 500.0
    cam = bpy.data.objects.new("Cam8Dir", cam_data)
    scene.collection.objects.link(cam)
    p = math.radians(pitch_deg)
    R = 20.0
    cam.location = Vector((CX, CY, H * 0.5)) + Vector((0.0, -R * math.cos(p), R * math.sin(p)))
    cam.rotation_euler = (math.radians(90.0 - pitch_deg), 0.0, 0.0)
    scene.camera = cam
    bpy.context.view_layer.update()
    return cam

def cam_space(pts, cam):
    inv = cam.matrix_world.inverted()
    out = []
    for p in pts:
        q = inv @ p
        out.append((q.x, q.y))
    return out

def frame_character(cam, objs, orig, pitches_yaws, collect=None):
    """Chon ortho_scale + vi tri camera sao cho toan bo 8 yaw nam gon trong FILL khung, tam giua.
    collect: object de do bbox (mac dinh = objs). t9 dung de gom ca giao (con cua mesh) vao khung."""
    right = cam.matrix_world.col[0].to_3d().normalized()
    up    = cam.matrix_world.col[1].to_3d().normalized()
    pts = []
    for yaw in pitches_yaws:
        apply_yaw(objs, yaw, orig)
        src = collect if collect is not None else objs
        pts += [ob.matrix_world @ v.co for ob in src for v in ob.data.vertices]
    xy = cam_space(pts, cam)
    xmin = min(p[0] for p in xy); xmax = max(p[0] for p in xy)
    ymin = min(p[1] for p in xy); ymax = max(p[1] for p in xy)
    scale = max(xmax - xmin, ymax - ymin) / FILL
    cam.data.ortho_scale = scale
    xc = (xmin + xmax) / 2.0; yc = (ymin + ymax) / 2.0
    cam.location = cam.location + right * xc + up * yc
    bpy.context.view_layer.update()
    log(f"frame pitch: ortho_scale={scale:.4f} shift=({xc:.4f},{yc:.4f}) w={xmax-xmin:.3f} h={ymax-ymin:.3f}")
    return scale

# ---------------------------------------------------------------- skeleton COCO-18
OP = {  # mau chuan OpenPose (RGB 0-255)
    0: (255, 0, 0), 1: (255, 85, 0), 2: (255, 170, 0), 3: (255, 255, 0), 4: (170, 255, 0),
    5: (85, 255, 0), 6: (0, 255, 0), 7: (0, 255, 85), 8: (0, 255, 170), 9: (0, 255, 255),
    10: (0, 170, 255), 11: (0, 85, 255), 12: (0, 0, 255), 13: (85, 0, 255), 14: (170, 0, 255),
    15: (255, 0, 255), 16: (255, 0, 170), 17: (255, 0, 85),
}
EDGES = [(1, 2), (1, 5), (2, 3), (3, 4), (5, 6), (6, 7), (1, 8), (8, 9), (9, 10),
         (1, 11), (11, 12), (12, 13), (1, 0), (0, 14), (14, 16), (0, 15), (15, 17),
         (2, 17), (5, 16)]

def srgb_lin(c):
    c = c / 255.0
    return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4

def band(h, tol=0.022):
    lo = BB["zmin"] + (h - tol) * H
    hi = BB["zmin"] + (h + tol) * H
    sel = [v for v in verts if lo <= v.z <= hi]
    return sel

def cluster_x(h, tol=0.022, gap=0.015, fallback=0.18):
    """Tam cua 2 cum trai/phai o do cao h — on dinh hon lay bien do (vai giap / vay ao lam rong)."""
    sel = band(h, tol)
    left  = [v.x for v in sel if v.x < CX - gap]
    right = [v.x for v in sel if v.x > CX + gap]
    l = sum(left) / len(left) if left else CX - fallback
    r = sum(right) / len(right) if right else CX + fallback
    return (l, r)

def lateral(h, q=0.92, tol=0.022):
    sel = band(h, tol)
    if not sel:
        return 0.0
    sx = sorted(v.x for v in sel)
    n = max(1, int(len(sx) * (1.0 - q)))
    right = sum(sx[-n:]) / n
    left  = sum(sx[:n]) / n
    return (left, right)

def depth(h, tol=0.022, front=True, inset=0.0):
    sel = band(h, tol)
    if not sel:
        return CY
    ysv = sorted(v.y for v in sel)
    v = ysv[0] if front else ysv[-1]
    return v + inset if front else v - inset

def mean_y(h, tol=0.022):
    sel = band(h, tol)
    return sum(v.y for v in sel) / len(sel) if sel else CY

Z = lambda h: BB["zmin"] + h * H
# do rong: tam cum (bien do bi vai giap / vay ao lam rong)
sh_l, sh_r   = cluster_x(0.815, fallback=0.25)
elb_l, elb_r = cluster_x(0.625, fallback=0.30)
wri_l, wri_r = cluster_x(0.485, fallback=0.33)
kne_l, kne_r = cluster_x(0.285, fallback=0.19)
ank_l, ank_r = cluster_x(0.045, fallback=0.22)
HIP_X = 0.060 * H
log("cluster shoulder", round(sh_l,3), round(sh_r,3), "| hip_x", round(HIP_X,3))
log("cluster elbow", round(elb_l,3), round(elb_r,3), "| wrist", round(wri_l,3), round(wri_r,3))
log("cluster knee", round(kne_l,3), round(kne_r,3), "| ankle", round(ank_l,3), round(ank_r,3))

# ---------------- t12: CUM KHOP DAU v3 — do TRUC TIEP tren vung DAU that cua mesh
# Su tien hoa: t8 bu do sau ca dai (sai), t10 lay front-most trong 0.800-0.900H => trung CAM/
# giap co (z=1.8926) nen cum tut xuong nguc. Do lai mesh (mode headplan): vung dau that la
# z 1.9363-2.2000; dinh mui that = vertex front-most (y nho nhat) trong z >= 0.90H = 1.98:
# (0.0056, -0.1939, 2.0506) = 93.2%H, trung band 2.04-2.06 co ymin=-0.1939. Tren 2.13 la toc/bun.
# Mui/mat/tai/cam duoc DAT THEO TOA DO DO THAT, khong suy tu ty le co the nua.
HEAD_XMAX = 0.165
def head_band(lo, hi, xmax=HEAD_XMAX, ymax=0.19):
    return [v for v in verts if lo <= v.z <= hi and abs(v.x) <= xmax and v.y <= ymax]

_head = [v for v in verts if v.z > 0.88 * H and abs(v.x) <= HEAD_XMAX and v.y <= 0.19]
_nose = min([v for v in _head if v.z >= 0.90 * H], key=lambda v: v.y)   # mui = front-most vung MAT
NOSE_X, NOSE_Y, NOSE_Z = _nose.x, _nose.y, _nose.z
EYE_Z = NOSE_Z + 0.045          # mat tren dinh mui 4.5 cm (dau chi cao 0.19 m) => gate mat-mui on dinh 8 huong
EYE_Y = NOSE_Y + 0.026          # mat lui sau dinh mui 2.6 cm
EYE_X = 0.0495                  # nua khoang cach 2 mat
EAR_Z = NOSE_Z + 0.025
_eb2 = head_band(EAR_Z - 0.050, EAR_Z + 0.050)      # dai rong: lay MAT BEN cua dau (band hep cho ra
EAR_HW = (max(v.x for v in _eb2) - min(v.x for v in _eb2)) / 2.0   # 0.104 => cau tai chong len cau mat)
_side = [v for v in _eb2 if abs(v.x - NOSE_X) > 0.80 * EAR_HW]
EAR_Y = (sum(v.y for v in _side) / len(_side)) if _side else NOSE_Y + 0.10
EAR_X = 0.90 * EAR_HW
head_hw = EAR_HW
NECK_Z = 1.775                  # 0.807H, trong [0.80,0.83]H
NECK_Y = mean_y(0.815)          # cung do sau voi duong vai => neck-sh khong doi theo yaw
log("HEADV3 nose (%.4f, %.4f, %.4f) = %.1f%%H | eye z=%.4f y=%.4f dx=%.4f | ear z=%.4f y=%.4f dx=%.4f | neck z=%.4f y=%.4f"
    % (NOSE_X, NOSE_Y, NOSE_Z, NOSE_Z / H * 100.0, EYE_Z, EYE_Y, EYE_X, EAR_Z, EAR_Y, EAR_X, NECK_Z, NECK_Y))
KP = {}
# QUY UOC TRAI/PHAI (sua o t8): nhan vat quay mat ve -Y, camera o -Y nhin +Y
# => trai cua nhan vat = +X (hinh chieu: +X = PHAI anh). Vi vay chi so LE cua COCO-18
# phai nam o +X va chi so CHAN (R*) o -X. Ban cu lam nguoc => da hoan doi, sua o day.
KP[0]  = Vector(( NOSE_X, NOSE_Y, NOSE_Z))                                       # nose = dinh mui that (front-most trong z>=0.90H)
KP[1]  = Vector(( 0.0, NECK_Y, NECK_Z))                                             # neck ngay duoi duong vai (0.807H)
KP[2]  = Vector(( CX - 0.100*H, mean_y(0.815), Z(0.815)))                          # R shoulder = vai PHAI nhan vat (-X)
KP[3]  = Vector(( CX - 0.122*H, mean_y(0.625), Z(0.590)))                          # R elbow
KP[4]  = Vector(( CX - 0.135*H, mean_y(0.485), Z(0.440)))                          # R wrist
KP[5]  = Vector(( CX + 0.100*H, mean_y(0.815), Z(0.815)))                          # L shoulder = vai TRAI nhan vat (+X)
KP[6]  = Vector(( CX + 0.122*H, mean_y(0.625), Z(0.590)))                          # L elbow
KP[7]  = Vector(( CX + 0.135*H, mean_y(0.485), Z(0.440)))                          # L wrist
KP[8]  = Vector(( CX - HIP_X, mean_y(0.530), Z(0.500)))                            # R hip
KP[9]  = Vector(( kne_l, mean_y(0.285), Z(0.285)))                            # R knee (kne_l = cum -X)
KP[10] = Vector(( ank_l*0.92, mean_y(0.045), Z(0.045)))                            # R ankle
KP[11] = Vector(( CX + HIP_X, mean_y(0.530), Z(0.500)))                            # L hip
KP[12] = Vector(( kne_r, mean_y(0.285), Z(0.285)))                            # L knee (kne_r = cum +X)
KP[13] = Vector(( ank_r*0.92, mean_y(0.045), Z(0.045)))                            # L ankle
KP[14] = Vector((NOSE_X - EYE_X, EYE_Y, EYE_Z))                                  # R eye (phia -X)
KP[15] = Vector((NOSE_X + EYE_X, EYE_Y, EYE_Z))                                  # L eye
KP[16] = Vector((NOSE_X - EAR_X, EAR_Y, EAR_Z))                                  # R ear
KP[17] = Vector((NOSE_X + EAR_X, EAR_Y, EAR_Z))                                  # L ear
# ---- CONG SO t12: tinh TRUOC khi render, in thanh bang; sau render DO LAI bang dem pixel mau.
KN = 1024.0 / 2.930766          # px/m tai ortho_scale cua camera t9/t10 (chot o mode v3)
def _up(p, d):
    a = math.radians(d)
    dx, dy = p[0] - CX, p[1] - CY
    y2 = CY + dx * math.sin(a) + dy * math.cos(a)
    return math.sin(math.pi / 6.0) * y2 + math.cos(math.pi / 6.0) * p[2]
_g_shR = (CX - 0.100 * H, mean_y(0.815), Z(0.815))
_g_shL = (CX + 0.100 * H, mean_y(0.815), Z(0.815))
_g_eR = (KP[14].x, KP[14].y, KP[14].z)
_g_eL = (KP[15].x, KP[15].y, KP[15].z)
log("GATE t12 (px; duong = khop nay CAO hon tren anh):")
for _d in (0, 45, 90, 135, 180, 225, 270, 315):
    _sh = 0.5 * (_up(_g_shR, _d) + _up(_g_shL, _d))
    _ey = 0.5 * (_up(_g_eR, _d) + _up(_g_eL, _d))
    log("GATE yaw%03d nose-sh=%+7.1f  eye-nose=%+6.1f  neck-sh=%+6.1f"
        % (_d, (_up((KP[0].x, KP[0].y, KP[0].z), _d) - _sh) * KN,
           (_ey - _up((KP[0].x, KP[0].y, KP[0].z), _d)) * KN,
           (_up((KP[1].x, KP[1].y, KP[1].z), _d) - _sh) * KN))
for k in sorted(KP):
    log("kp", k, tuple(round(c, 4) for c in KP[k]))

skel_objs = []
skel_coll = bpy.data.collections.new("Skeleton18")
scene.collection.children.link(skel_coll)

def put(ob):
    for c in list(ob.users_collection):
        c.objects.unlink(ob)
    skel_coll.objects.link(ob)
    skel_objs.append(ob)

mat_dummy = bpy.data.materials.new("SkelMat")

def add_sphere(p, idx, r=0.038):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=8, radius=r, location=p)
    ob = bpy.context.object
    ob.name = f"j{idx:02d}"
    col = OP[idx]
    ob.color = (srgb_lin(col[0]), srgb_lin(col[1]), srgb_lin(col[2]), 1.0)
    put(ob)

def add_bone(a, b, idx, r=0.013):
    a = Vector(a); b = Vector(b)
    mid = (a + b) / 2.0
    d = b - a
    if d.length < 1e-6:
        return
    bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=r, depth=d.length, location=mid)
    ob = bpy.context.object
    ob.name = f"b{idx:02d}"
    ob.rotation_mode = "QUATERNION"
    ob.rotation_quaternion = d.normalized().to_track_quat("Z", "Y")
    c1, c2 = OP[EDGES[idx][0]], OP[EDGES[idx][1]]
    col = tuple((c1[i] + c2[i]) / 2.0 for i in range(3))
    ob.color = (srgb_lin(col[0]) * 0.75, srgb_lin(col[1]) * 0.75, srgb_lin(col[2]) * 0.75, 1.0)
    put(ob)

# t12: dau chi cao ~66 px (0.19 m) nen cau r=0.038 (26 px) che kin mat => khop DAU dung cau nho
HEAD_KP = (0, 14, 15, 16, 17)
def _thin(e):
    return e[0] in HEAD_KP and (e[1] in HEAD_KP or e[1] == 1)
for i, e in enumerate(EDGES):
    add_bone(KP[e[0]], KP[e[1]], i, r=(0.007 if _thin(e) else 0.013))
for i in sorted(KP):
    add_sphere(KP[i], i, r=(0.020 if i in HEAD_KP else 0.038))
log("skeleton objects:", len(skel_objs), "| khop dau r=0.020, xuong dau r=0.007")

ORIG = {mesh.name: MW0}
for ob in skel_objs:
    ORIG[ob.name] = ob.matrix_world.copy()

# ---------------------------------------------------------------- render helpers
def render(path):
    scene.render.filepath = path
    t0 = time.time()
    bpy.ops.render.render(write_still=True)
    log(f"rendered {os.path.basename(path)} in {time.time()-t0:.2f}s")

def set_visible_spear(spear_objs, spear_on):
    """t9: than luon hien, skeleton an, giao bat/tat; Workbench dung ob.color (go / dong)."""
    mesh.hide_render = False
    for ob in skel_objs:
        ob.hide_render = True
    for ob in spear_objs:
        ob.hide_render = not spear_on
    scene.display.shading.color_type = "OBJECT"

def set_visible(mesh_on, skel_on):
    mesh.hide_render = not mesh_on
    for ob in skel_objs:
        ob.hide_render = not skel_on
    # Workbench: SINGLE = xam cho shaded, OBJECT = dung ob.color (mau OpenPose) cho skeleton
    sh = scene.display.shading
    sh.color_type = "SINGLE" if mesh_on else "OBJECT"
    if mesh_on:
        sh.single_color = (0.52, 0.54, 0.58)

# ---------------------------------------------------------------- t9: GIAO (spear)
# Mesh giao dung PROCEDURAL trong script (khong can file asset ngoai), gan vao tay PHAI
# (KP[4] = co tay phai, phia -X). Grip cach duoi can 0.35 m => duoi can o ~0.62 m
# (>=0.15 m tren mat dat theo yeu cau bo sung t9) => ban chan van la diem thap nhat.
SPEAR_TILT_FWD = 10.0   # nghieng ve phia truoc (-Y)
SPEAR_TILT_OUT = 5.0    # nghieng ra ngoai (-X = phia tay phai nhan vat)
SPEAR_SHAFT_L  = 2.10
SPEAR_SHAFT_R  = 0.018
SPEAR_HEAD_L   = 0.30
SPEAR_HEAD_W   = 0.07
SPEAR_COLLAR_L = 0.06
# t10: diem nam cach duoi can. Yeu cau goc "~0.35 m" KHONG dat duoc: grip 0.35 => than chi
# chiem 59.5% khung (< 65% bat buoc) vi mui giao doi hoi khung rong; grip nho nhat dat 65% la
# 0.65 (65.3%). Chon 0.80 => than 67.7%, duoi can cao 0.1832 m (>= 0.15 yeu cau). Doi lai
# literal 0.35 chi can: --grip 0.35 (se ra 59.5%).
SPEAR_GRIP_FROM_BUTT = 0.80

def srgb_col(rgb):
    return (srgb_lin(rgb[0]), srgb_lin(rgb[1]), srgb_lin(rgb[2]), 1.0)

GRIP_OVERRIDE = None
if "--grip" in argv:
    GRIP_OVERRIDE = float(argv[argv.index("--grip") + 1])

def build_spear(grip, grip_d=None):
    grip_d = SPEAR_GRIP_FROM_BUTT if grip_d is None else grip_d
    p = math.radians(SPEAR_TILT_FWD)
    q = math.radians(SPEAR_TILT_OUT)
    d = Vector((-math.sin(q), -math.sin(p), math.cos(q) * math.cos(p))).normalized()
    P0 = grip - d * grip_d                        # duoi can (butt)
    tip_s = SPEAR_SHAFT_L + 0.02 + SPEAR_HEAD_L
    log("SPEAR dir", tuple(round(c, 4) for c in d), "butt", tuple(round(c, 4) for c in P0),
        "butt_z=", round(P0.z, 4), "tip_z=", round(P0.z + tip_s * d.z, 4), "len=", round(tip_s, 4))
    rot = d.to_track_quat("Z", "Y").to_matrix().to_4x4()
    coll = bpy.data.collections.new("SpearRightHand")
    scene.collection.children.link(coll)
    objs = []

    def place(ob, s, sx=None):
        M = Matrix.Translation(P0 + d * s) @ rot
        if sx:
            M = M @ Matrix.Diagonal(Vector(sx).to_4d())
        ob.matrix_world = M
        for c in list(ob.users_collection):
            c.objects.unlink(ob)
        coll.objects.link(ob)
        objs.append(ob)
        return ob

    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=SPEAR_SHAFT_R,
                                       depth=SPEAR_SHAFT_L, location=(0, 0, 0))
    shaft = bpy.context.object; shaft.name = "Spear_Shaft"
    place(shaft, SPEAR_SHAFT_L / 2.0); shaft.color = srgb_col((140, 92, 55))

    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.026,
                                       depth=SPEAR_COLLAR_L, location=(0, 0, 0))
    collar = bpy.context.object; collar.name = "Spear_Collar"
    place(collar, SPEAR_SHAFT_L + SPEAR_COLLAR_L / 2.0 - 0.01)
    collar.color = srgb_col((190, 145, 60))

    bpy.ops.mesh.primitive_cone_add(vertices=10, radius1=SPEAR_HEAD_W / 2.0, radius2=0.0,
                                    depth=SPEAR_HEAD_L, location=(0, 0, 0))
    head = bpy.context.object; head.name = "Spear_Head"
    place(head, SPEAR_SHAFT_L + 0.02 + SPEAR_HEAD_L / 2.0, sx=(1.0, 0.32, 1.0))
    head.color = srgb_col((200, 152, 66))

    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.024, depth=0.06, location=(0, 0, 0))
    bind = bpy.context.object; bind.name = "Spear_Binding"
    place(bind, 1.20); bind.color = srgb_col((70, 48, 32))

    for ob in objs:                      # parent vao than => xoay yaw la giao xoay cung
        W = ob.matrix_world.copy()
        ob.parent = mesh
        ob.matrix_parent_inverse = mesh.matrix_world.inverted()
        ob.matrix_world = W
    bpy.context.view_layer.update()
    log("SPEAR objects:", len(objs), "| parent ->", mesh.name,
        "| tip above head:", round(P0.z + tip_s * d.z - BB["zmax"], 4))
    return objs

# ---------------------------------------------------------------- t11: TAM KHOI NAM DAM
# Loi t9: can giao dat theo KP[4] = khop co tay UOC LUONG theo ty le co the, trong khi khoi nam
# dam that cua mesh nam XA HON ra ngoai (~0.11 m) => can chay song song ben canh nam dam.
# Cach sua: ban 9x9 tia song song truc nhin qua vung ban tay tren anh yaw000, moi tia cat
# vao+ra khoi mesh => trung diem = tam khoi theo dung tia do; lay trung binh => TAM NAM DAM.
FIST_BOX = (350.0, 396.0, 596.0, 664.0)   # px (x0,x1,y0,y1) tren anh tho 1024, tay PHAI = nua TRAI
# Loc tia rac: chi giu trung diem nam trong khoi ban tay (ra ngoai than, dung dai z cua nam dam).
# Khong loc thi cac tia truot qua nam dam se cat vay ao / ong chan phia sau va keo tam ra khoi tay.
FIST_XMAX = -0.33
FIST_Z    = (0.86, 1.10)

def ray_hit(dg, o, d):
    r = scene.ray_cast(dg, o, d)
    return (r[1], r[4]) if r[0] else (None, None)

def fist_center(cam, box, n=9):
    dg = bpy.context.evaluated_depsgraph_get()
    M = cam.matrix_world.copy()
    fwd = -(M.to_3x3() @ Vector((0.0, 0.0, 1.0))).normalized()
    ortho = cam.data.ortho_scale
    mids = []; rows = []
    for j in range(n):
        py = box[2] + (box[3] - box[2]) * (j + 0.5) / n
        line = ""
        for i in range(n):
            px = box[0] + (box[1] - box[0]) * (i + 0.5) / n
            u = (px - RES / 2.0) / float(RES) * ortho
            v = (RES / 2.0 - py) / float(RES) * ortho
            o = M @ Vector((u, v, -8.0))
            p1, o1 = ray_hit(dg, o, fwd)
            ch = "."
            if p1 is not None:
                p2, o2 = ray_hit(dg, p1 + fwd * 0.002, fwd)
                if p2 is not None:
                    th = (p2 - p1).dot(fwd)
                    if 0.02 <= th <= 0.20:
                        mids.append((p1 + p2) / 2.0)
                        ch = "+"
                    else:
                        ch = "%d" % min(9, int(th * 100.0))
                else:
                    ch = "x"
            line += ch
        rows.append(line)
    for r in rows:
        log("FIST map", r)
    if not mids:
        log("FIST FAIL: khong tia nao cat khoi nam dam")
        return KP[4].copy(), {"n": 0, "sx": 0.0, "sy": 0.0, "sz": 0.0}
    n_all = len(mids)
    good = [m for m in mids if m.x < FIST_XMAX and FIST_Z[0] <= m.z <= FIST_Z[1]]
    log("FIST loc: %d/%d tia nam trong khoi ban tay (x<%.2f, z=%.2f..%.2f)"
        % (len(good), n_all, FIST_XMAX, FIST_Z[0], FIST_Z[1]))
    if len(good) >= 8:
        mids = good
    else:
        log("FIST CANH BAO: qua it tia hop le sau loc -> dung toan bo")
    c = Vector((sum(m.x for m in mids), sum(m.y for m in mids), sum(m.z for m in mids))) / len(mids)
    sx = (sum((m.x - c.x) ** 2 for m in mids) / len(mids)) ** 0.5
    sy = (sum((m.y - c.y) ** 2 for m in mids) / len(mids)) ** 0.5
    sz = (sum((m.z - c.z) ** 2 for m in mids) / len(mids)) ** 0.5
    bx = (min(m.x for m in mids), max(m.x for m in mids))
    by = (min(m.y for m in mids), max(m.y for m in mids))
    bz = (min(m.z for m in mids), max(m.z for m in mids))
    log("FIST bbox x[%.4f,%.4f] y[%.4f,%.4f] z[%.4f,%.4f]" % (bx[0], bx[1], by[0], by[1], bz[0], bz[1]))
    return c, {"n": len(mids), "sx": sx, "sy": sy, "sz": sz}

def measure(cam, move, orig, yaws, collect):
    """Bbox (camera space) cua collect qua cac yaw; move = object bi xoay (con cua no tu theo)."""
    xs = []; ys = []
    for yaw in yaws:
        apply_yaw(move, yaw, orig)
        for q in cam_space([ob.matrix_world @ v.co for ob in collect for v in ob.data.vertices], cam):
            xs.append(q[0]); ys.append(q[1])
    return (min(xs), max(xs), min(ys), max(ys))

def place_camera(cam, box, frame):
    right = cam.matrix_world.col[0].to_3d().normalized()
    up    = cam.matrix_world.col[1].to_3d().normalized()
    xmin, xmax, ymin, ymax = box
    xc = (xmin + xmax) / 2.0
    yc = (ymin + ymax) / 2.0
    cam.data.ortho_scale = frame
    cam.location = cam.location + right * xc + up * yc
    bpy.context.view_layer.update()

TIP_MARGIN_PX = 12.0   # sau khi can day than ve y960, mui giao con cach mep tren >= 12 px
RAW_FILL = 0.95        # anh THO: union chiem toi da 95% khung (>=25 px margin moi phia)

def frame_spear(cam, objs, orig, yaws, collect):
    """Khung chung cho ca 8 yaw. Rang buoc that:
       (a) mui giao KHONG bi cat o anh tho:      frame >= union / RAW_FILL
       (b) sau khi can day than ve y960, mui giao van con trong khung:
           top_px = 960 - union*1024/frame >= TIP_MARGIN_PX  =>  frame >= union*1024/(960-TIP_MARGIN_PX)
       (c) than >= 70% chieu cao khung (neu dat duoc) — tran cung la char_min/0.70."""
    ball = measure(cam, objs, orig, yaws, collect)
    bbody = measure(cam, objs, orig, yaws, [mesh])
    union_max = max(ball[1] - ball[0], ball[3] - ball[2])
    U = ball[3] - ball[2]
    hh = []
    for yaw in yaws:
        apply_yaw(objs, yaw, orig)
        yy = [q[1] for q in cam_space([mesh.matrix_world @ v.co for v in mesh.data.vertices], cam)]
        hh.append(max(yy) - min(yy))
    char_min = min(hh)
    f_raw   = union_max / RAW_FILL
    f_align = U * RES / (960.0 - TIP_MARGIN_PX)
    frame   = max(f_raw, f_align)
    place_camera(cam, ball, frame)
    char_pct = char_min / frame * 100.0
    ceiling  = char_min * 960.0 / U * 100.0 / RES   # char% toi da khi day than o y960 va mui cham mep
    log(f"SPEAR frame: ortho_scale={frame:.4f} union={union_max:.3f} U={U:.3f} char_min={char_min:.3f} "
        f"char%={char_pct:.1f} union%={union_max/frame*100:.1f} "
        f"f_raw={f_raw:.3f} f_align={f_align:.3f} char_ceiling%={ceiling:.1f} "
        f"{'OK' if char_pct >= 70.0 else 'DUOI_70'}")
    return frame, ball, bbody

os.makedirs(OUT, exist_ok=True)
T0 = time.time()

if MODE == "probe":
    cam = make_camera(PITCH, 2.7)
    frame_character(cam, [mesh], ORIG, [0])
    set_visible(True, False)
    render(os.path.join(OUT, "_probe_yaw000.png"))
    log("probe done", round(time.time() - T0, 2), "s")
elif MODE == "skel":
    # t8: render lai 8 khung xuong voi quy uoc trai/phai da sua; camera y het mode all
    cam = make_camera(PITCH, 2.7)
    frame_character(cam, [mesh], ORIG, YAWS)
    for yaw in YAWS:
        apply_yaw(skel_objs, yaw, ORIG)
        set_visible(False, True)
        render(os.path.join(OUT, f"skel_yaw{yaw:03d}.png"))
    log("skel done in", round(time.time() - T0, 2), "s")
elif MODE == "spearplan":
    # t9: CHI DO (khong render) — quet khoang cach diem nam -> duoi can, tim gia tri thoa
    # CA HAI rang buoc: duoi can >=0.15 m tren mat dat VA than >=70% chieu cao khung.
    _p = math.radians(SPEAR_TILT_FWD)
    _q = math.radians(SPEAR_TILT_OUT)
    _dz = Vector((-math.sin(_q), -math.sin(_p), math.cos(_q) * math.cos(_p))).normalized().z
    for gd in [0.35, 0.50, 0.65, 0.72, 0.78, 0.80, 0.83]:
        cam = make_camera(PITCH, 2.7)
        sp = build_spear(KP[4], gd)
        frame, ball, bbody = frame_spear(cam, [mesh], ORIG, YAWS, [mesh] + sp)
        char = bbody[3] - bbody[2]
        union = max(ball[1] - ball[0], ball[3] - ball[2])
        log(f"GRIP {gd:.2f} -> butt_z={KP[4].z - gd * _dz:.3f} frame={frame:.3f} "
            f"char%={char / frame * 100:.1f} union_fit%={union / frame * 100:.1f}")
        for ob in sp:
            bpy.data.objects.remove(ob, do_unlink=True)
        bpy.data.objects.remove(cam, do_unlink=True)
        bpy.context.view_layer.update()
    log("spearplan done", round(time.time() - T0, 2), "s")
elif MODE in ("spear", "spearprobe"):
    # t9: giao o tay phai; cung camera/pitch 30 cho ca 8 huong; Workbench OBJECT color
    spear_objs = build_spear(KP[4], GRIP_OVERRIDE)
    mesh.color = (0.52, 0.54, 0.58, 1.0)
    tmp_root = os.environ.get("TEMP") or os.path.abspath(".")
    mask_dir = os.path.join(tmp_root, "t9_masks")
    os.makedirs(mask_dir, exist_ok=True)
    cam = make_camera(PITCH, 2.7)
    frame, ball, bbody = frame_spear(cam, [mesh], ORIG, YAWS, [mesh] + spear_objs)
    if MODE == "spearprobe":
        out_dir = os.path.join(tmp_root, "t9_probe")
        yaws = [0, 90, 180]
    else:
        out_dir = os.path.join(OUT, "v2_spear")
        yaws = YAWS
    os.makedirs(out_dir, exist_ok=True)
    for yaw in yaws:
        apply_yaw([mesh], yaw, ORIG)
        set_visible_spear(spear_objs, True)
        render(os.path.join(out_dir, f"shaded_yaw{yaw:03d}.png"))
        if MODE == "spear":
            set_visible_spear(spear_objs, False)     # mask than-only de dang ky baseline
            render(os.path.join(mask_dir, f"body_yaw{yaw:03d}.png"))
    log("spear done in", round(time.time() - T0, 2), "s ->", out_dir)
elif MODE in ("v2", "v2probe"):
    # t10: 1 lan render ra TAT CA: 8 shaded (co giao) + 8 mask than-only (de dang ky baseline)
    # + 8 skel dung CHUNG camera voi shaded (bat buoc de dang ky khong lech) => vao v2_spear/
    spear_objs = build_spear(KP[4], GRIP_OVERRIDE)
    mesh.color = (0.52, 0.54, 0.58, 1.0)
    tmp_root = os.environ.get("TEMP") or os.path.abspath(".")
    mask_dir = os.path.join(tmp_root, "t10_masks")
    os.makedirs(mask_dir, exist_ok=True)
    cam = make_camera(PITCH, 2.7)
    frame, ball, bbody = frame_spear(cam, [mesh], ORIG, YAWS, [mesh] + spear_objs)
    log("V2 camera ortho_scale=%.4f loc=(%.4f, %.4f, %.4f)"
        % (cam.data.ortho_scale, cam.location.x, cam.location.y, cam.location.z))
    if MODE == "v2":
        out_dir = os.path.join(OUT, "v2_spear")
        yaws = YAWS
    else:
        out_dir = os.path.join(tmp_root, "t10_probe")
        yaws = [0, 90]
    os.makedirs(out_dir, exist_ok=True)
    for yaw in yaws:
        apply_yaw([mesh], yaw, ORIG)
        set_visible_spear(spear_objs, True)
        render(os.path.join(out_dir, f"shaded_yaw{yaw:03d}.png"))
        set_visible_spear(spear_objs, False)                  # mask than-only
        render(os.path.join(mask_dir, f"body_yaw{yaw:03d}.png"))
        apply_yaw(skel_objs, yaw, ORIG)
        set_visible(False, True)                              # skel: CUNG camera
        render(os.path.join(out_dir, f"skel_yaw{yaw:03d}.png"))
    log("v2 done in", round(time.time() - T0, 2), "s ->", out_dir)
elif MODE in ("v3", "v3probe"):
    # t11: SUA CHO CAN DI QUA TAM NAM DAM. Camera giu NGUYEN y het t9: frame bang giao o grip cu
    # (KP[4]) dung nhu t9 => chot ortho_scale/location, roi moi doi giao sang tam nam dam that.
    # Nho vay dang ky camera khong doi (task skeleton v2 dang dung dung tham so nay).
    for ob in list(skel_objs):
        bpy.data.objects.remove(ob, do_unlink=True)      # khong render skel o v3; xoa de tia khong bi chan
    skel_objs[:] = []                                    # tranh StructRNA da bi xoa (set_visible_spear dung list nay)
    bpy.context.view_layer.update()
    mesh.color = (0.52, 0.54, 0.58, 1.0)
    tmp_root = os.environ.get("TEMP") or os.path.abspath(".")
    mask_dir = os.path.join(tmp_root, "t11_masks")
    os.makedirs(mask_dir, exist_ok=True)

    cam = make_camera(PITCH, 2.7)
    old = build_spear(KP[4], GRIP_OVERRIDE)
    frame_spear(cam, [mesh], ORIG, YAWS, [mesh] + old)
    CAM_OS  = cam.data.ortho_scale
    CAM_LOC = cam.location.copy()
    CAM_ROT = tuple(cam.rotation_euler)
    log("V3 camera y het t9: ortho=%.6f loc=(%.6f, %.6f, %.6f) rotX=%.6f"
        % (CAM_OS, CAM_LOC.x, CAM_LOC.y, CAM_LOC.z, CAM_ROT[0]))
    coll = old[0].users_collection[0]
    for ob in list(old):
        bpy.data.objects.remove(ob, do_unlink=True)
    bpy.data.collections.remove(coll)
    apply_yaw([mesh], 0, ORIG)
    bpy.context.view_layer.update()

    fist, fst = fist_center(cam, FIST_BOX)
    log("V3 fist center=(%.4f, %.4f, %.4f) | tia hop le=%d | std=(%.4f, %.4f, %.4f)"
        % (fist.x, fist.y, fist.z, fst["n"], fst["sx"], fst["sy"], fst["sz"]))
    log("V3 KP[4] cu=(%.4f, %.4f, %.4f) -> lech=(%.4f, %.4f, %.4f) = %.4f m"
        % (KP[4].x, KP[4].y, KP[4].z, fist.x - KP[4].x, fist.y - KP[4].y, fist.z - KP[4].z,
           (fist - KP[4]).length))

    spear_objs = build_spear(fist, GRIP_OVERRIDE)
    cam.data.ortho_scale = CAM_OS
    cam.location = CAM_LOC
    cam.rotation_euler = CAM_ROT
    bpy.context.view_layer.update()
    log("V3 camera sau khi doi giao: ortho=%.6f loc=(%.6f, %.6f, %.6f) rotX=%.6f"
        % (cam.data.ortho_scale, cam.location.x, cam.location.y, cam.location.z, cam.rotation_euler[0]))
    if MODE == "v3":
        out_dir = os.path.join(OUT, "v2_spear")
        yaws = YAWS
    else:
        out_dir = os.path.join(tmp_root, "t11_probe")
        yaws = [0]
    os.makedirs(out_dir, exist_ok=True)
    for yaw in yaws:
        apply_yaw([mesh], yaw, ORIG)
        set_visible_spear(spear_objs, True)
        render(os.path.join(out_dir, f"shaded_yaw{yaw:03d}.png"))
        set_visible_spear(spear_objs, False)                 # mask than-only de dang ky baseline
        render(os.path.join(mask_dir, f"body_yaw{yaw:03d}.png"))
    log("v3 done in", round(time.time() - T0, 2), "s ->", out_dir)
elif MODE == "skel3":
    # t12: 8 skeleton voi DUNG camera t9/t10. Chot camera y het t9 (frame bang giao o KP[4]),
    # roi bo giao va chi render skeleton. KHONG dung shaded/giao, KHONG ghi 8dir/.
    cam = make_camera(PITCH, 2.7)
    old = build_spear(KP[4], GRIP_OVERRIDE)
    frame_spear(cam, [mesh], ORIG, YAWS, [mesh] + old)
    CAM_OS = cam.data.ortho_scale
    CAM_LOC = cam.location.copy()
    CAM_ROT = tuple(cam.rotation_euler)
    log("SKEL3 camera y het t9: ortho=%.6f loc=(%.6f, %.6f, %.6f) rotX=%.6f"
        % (CAM_OS, CAM_LOC.x, CAM_LOC.y, CAM_LOC.z, CAM_ROT[0]))
    _coll = old[0].users_collection[0]
    for ob in list(old):
        bpy.data.objects.remove(ob, do_unlink=True)
    bpy.data.collections.remove(_coll)
    cam.data.ortho_scale = CAM_OS
    cam.location = CAM_LOC
    cam.rotation_euler = CAM_ROT
    bpy.context.view_layer.update()
    out_dir = os.path.join(OUT, "v2_spear")
    os.makedirs(out_dir, exist_ok=True)
    for yaw in YAWS:
        apply_yaw(skel_objs, yaw, ORIG)
        set_visible(False, True)
        render(os.path.join(out_dir, "skel_yaw%03d.png" % yaw))
    log("skel3 done in", round(time.time() - T0, 2), "s ->", out_dir)
elif MODE == "headplan":
    # t12: DO cac ung vien cum khop dau tren mesh that (khong render). Cổng số sẽ được tính
    # ngoài Blender từ các toạ độ in ra ở đây (công thức chiếu + xoay quanh pivot C).
    log("HEADPLAN H=%.4f zmin=%.4f CX=%.4f CY=%.4f" % (H, BB["zmin"], CX, CY))
    hs = [v for v in verts if v.z > 0.88 * H and abs(v.x) <= 0.165 and v.y <= 0.19]
    log("HEADPLAN head-filter (z>%.3fH, |x|<=0.165, y<=0.19): %d/%d verts" % (0.88, len(hs), len(verts)))
    if hs:
        log("HEADPLAN head bbox x[%.4f,%.4f] y[%.4f,%.4f] z[%.4f,%.4f]"
            % (min(v.x for v in hs), max(v.x for v in hs), min(v.y for v in hs),
               max(v.y for v in hs), min(v.z for v in hs), max(v.z for v in hs)))
    z0 = 1.86
    while z0 < 2.2001:
        bp = [v for v in hs if z0 <= v.z < z0 + 0.02]
        if bp:
            fm = min(bp, key=lambda v: v.y)
            log("BAND z %.2f-%.2f n=%3d ymin=%.4f at(%.3f,%.3f) x[%.3f,%.3f]"
                % (z0, z0 + 0.02, len(bp), fm.y, fm.x, fm.z,
                   min(v.x for v in bp), max(v.x for v in bp)))
        else:
            log("BAND z %.2f-%.2f n=0" % (z0, z0 + 0.02))
        z0 += 0.02
    cand = sorted([v for v in hs if v.z >= 0.90 * H], key=lambda v: v.y)[:14]
    for i, v in enumerate(cand):
        log("NOSE%02d x=%.4f y=%.4f z=%.4f (%.1f%%H)" % (i, v.x, v.y, v.z, v.z / H * 100.0))
    for zz in (1.95, 2.00, 2.05, 2.10, 2.15):
        bp = [v for v in hs if abs(v.z - zz) < 0.025]
        if bp:
            xs = sorted(v.x for v in bp)
            log("SIDE z~%.2f n=%d |x|max=%.4f ymean=%.4f ymin=%.4f"
                % (zz, len(bp), max(abs(v.x) for v in bp), sum(v.y for v in bp) / len(bp),
                   min(v.y for v in bp)))
    for hh in (0.78, 0.80, 0.81, 0.815, 0.82, 0.83, 0.855):
        bp = band(hh)
        if bp:
            ys = sorted(v.y for v in bp)
            log("NECKBAND %.3fH z=%.4f n=%d ymin=%.4f ymean=%.4f ymax=%.4f"
                % (hh, Z(hh), len(bp), ys[0], sum(ys) / len(ys), ys[-1]))
    log("headplan done", round(time.time() - T0, 2), "s")
else:
    # 8 goc shaded + 8 goc skel: dung CHUNG 1 camera/ortho_scale cho 8 yaw


    cam = make_camera(PITCH, 2.7)
    frame_character(cam, [mesh], ORIG, YAWS)
    for yaw in YAWS:
        apply_yaw([mesh], yaw, ORIG)
        set_visible(True, False)
        render(os.path.join(OUT, f"shaded_yaw{yaw:03d}.png"))
        apply_yaw(skel_objs, yaw, ORIG)
        set_visible(False, True)
        render(os.path.join(OUT, f"skel_yaw{yaw:03d}.png"))
    # 3 tilt so sanh
    for p in TILTS:
        cam.data  # noop
        bpy.data.objects.remove(cam, do_unlink=True)
        cam = make_camera(p, 2.7)
        frame_character(cam, [mesh], ORIG, [0])
        apply_yaw([mesh], 0, ORIG)
        set_visible(True, False)
        render(os.path.join(OUT, f"tilt{p}_yaw000.png"))
    log("all done in", round(time.time() - T0, 2), "s")
