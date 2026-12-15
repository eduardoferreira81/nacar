"""Deterministic per-face box UVs for generated Nácar character meshes."""
from mathutils import Vector


def ensure_surface_uv(mesh, scale=1.8):
    # Project in mesh space, preserving skin weights, topology and material slots.
    if mesh.uv_layers.active:
        data = mesh.uv_layers.active.data
        if data and any((uv.uv - data[0].uv).length > 0.0001 for uv in data):
            return False
    layer = mesh.uv_layers.active or mesh.uv_layers.new(name='SurfaceUV')
    mesh.update()
    for face in mesh.polygons:
        normal = face.normal
        axis = max(range(3), key=lambda i: abs(normal[i]))
        for index in face.loop_indices:
            p = mesh.vertices[mesh.loops[index].vertex_index].co
            if axis == 0:
                u, v = p.y * (1 if normal.x > 0 else -1), p.z
            elif axis == 1:
                u, v = p.x * (-1 if normal.y > 0 else 1), p.z
            else:
                u, v = p.x * (1 if normal.z > 0 else -1), p.y
            layer.data[index].uv = (u*scale, v*scale)
    mesh.update()
    return True
