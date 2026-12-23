extends RefCounted
# Checks that the middle of a saved frame reaches the thing a shot was written
# to show. A miss is printed as a "CAPTURE miss" line, which capture.mjs passes
# on. It changes nothing in the bay, so the frames stay as they are.
#
# The line runs from the camera through the middle of the frame, over what is
# drawn rather than what collides, because a sign has no collision shape. It
# passes through see-through things, such as the box of a drop point or a beam,
# unless the see-through thing is the named one.


static func check(bay: Node, shot: String, wanted: String) -> void:
	if wanted.is_empty():
		return
	var start := "CAPTURE miss %s: should show %s " % [shot, wanted]
	if not _holds(bay, wanted):
		print(start, "but the bay holds nothing of that name")
		return
	for hit in _hits(bay):
		if _is_part_of(hit.node, wanted, bay):
			return
		if not hit.see_through:
			print(start, "but reaches ", bay.get_path_to(hit.node))
			return
	print(start, "but reaches nothing")


# A part's mesh is named after the part with "-mesh" behind it.
static func _names(wanted: String) -> Array:
	return [wanted, wanted + "-mesh"]


static func _holds(bay: Node, wanted: String) -> bool:
	return _names(wanted).any(func(n): return bay.find_child(n, true, false) != null)


static func _is_part_of(node: Node, wanted: String, bay: Node) -> bool:
	while node != null and node != bay:
		if String(node.name) in _names(wanted):
			return true
		node = node.get_parent()
	return false


# Everything drawn that the line crosses, nearest first.
static func _hits(bay: Node) -> Array:
	var camera := bay.get_viewport().get_camera_3d()
	var middle := bay.get_viewport().get_visible_rect().size / 2
	var line := {
		"from": camera.project_ray_origin(middle),
		"along": camera.project_ray_normal(middle),
		"camera": camera,
	}
	var hits := []
	var nodes: Array[Node] = [bay]
	while not nodes.is_empty():
		var node: Node = nodes.pop_back()
		# A viewport of its own holds another world.
		if node is SubViewport:
			continue
		nodes.append_array(node.get_children(true))
		if _drawn(node, camera):
			_cross(node, line, hits)
	hits.sort_custom(func(a, b): return a.distance < b.distance)
	return hits


static func _drawn(node: Node, camera: Camera3D) -> bool:
	return (node is GeometryInstance3D and node.is_visible_in_tree()
			and node.layers & camera.cull_mask != 0)


static func _cross(node: GeometryInstance3D, line: Dictionary, hits: Array) -> void:
	if node is MeshInstance3D and node.mesh != null:
		_cross_mesh(node, node.global_transform, node.mesh, line, hits)
	elif node is MultiMeshInstance3D and node.multimesh != null:
		var many: MultiMesh = node.multimesh
		for i in many.instance_count:
			var place: Transform3D = node.global_transform * many.get_instance_transform(i)
			_cross_mesh(node, place, many.mesh, line, hits)
	elif node is CSGShape3D and node.is_root_shape():
		var meshes: Array = node.get_meshes()
		for i in range(0, meshes.size(), 2):
			_cross_mesh(node, node.global_transform * meshes[i], meshes[i + 1], line, hits)
	elif node is Label3D:
		var place: Transform3D = node.global_transform
		if node.billboard != BaseMaterial3D.BILLBOARD_DISABLED:
			place = Transform3D(line.camera.global_basis, node.global_position)
		# A label is drawn toward its +Z, and from behind only when double sided.
		if node.double_sided or place.basis.z.dot(line.along) < 0.0:
			_cross_triangles(node, place, node.generate_triangle_mesh(), "both", false, line, hits)


static func _cross_mesh(
		node: GeometryInstance3D, place: Transform3D, mesh: Mesh, line: Dictionary, hits: Array) -> void:
	if mesh == null or place.basis.determinant() == 0.0:
		return
	var local := place.affine_inverse()
	if mesh.get_aabb().intersects_ray(local * line.from, local.basis * line.along) == null:
		return
	var materials := _materials(node, mesh)
	var through := not materials.is_empty() and materials.all(_lets_light_through)
	_cross_triangles(node, place, mesh.generate_triangle_mesh(), _faces(materials), through, line, hits)


# The nearest crossing of a face the renderer draws: a face turned away from the
# camera is not seen, unless its material draws both sides.
static func _cross_triangles(
		node: Node, place: Transform3D, triangles: TriangleMesh, faces: String,
		see_through: bool, line: Dictionary, hits: Array) -> void:
	if triangles == null:
		return
	var local := place.affine_inverse()
	var from: Vector3 = local * line.from
	var along: Vector3 = (local.basis * line.along).normalized()
	var corners := triangles.get_faces()
	var hit := triangles.intersect_ray(from, along)
	while not hit.is_empty():
		var at: int = hit.face_index * 3
		# Godot draws the side from which a face's corners run clockwise.
		var front := Plane(corners[at], corners[at + 1], corners[at + 2]).normal.dot(along) < 0.0
		if faces == "both" or front == (faces == "front"):
			var distance: float = line.from.distance_to(place * hit.position)
			hits.append({ "node": node, "distance": distance, "see_through": see_through })
			return
		hit = triangles.intersect_ray(hit.position + along * 0.001, along)


static func _materials(node: GeometryInstance3D, mesh: Mesh) -> Array:
	return range(mesh.get_surface_count()).map(func(surface):
		if node.material_override != null:
			return node.material_override
		if node is MeshInstance3D:
			return node.get_active_material(surface)
		return mesh.surface_get_material(surface))


# Which faces are drawn. A mesh whose surfaces differ counts as drawing both.
static func _faces(materials: Array) -> String:
	var sides := {}
	for material in materials:
		sides[_side(material)] = true
	return sides.keys()[0] if sides.size() == 1 else "both"


static func _side(material: Material) -> String:
	if material is BaseMaterial3D:
		return ["front", "back", "both"][material.cull_mode]
	if material is ShaderMaterial and material.shader != null:
		if material.shader.code.contains("cull_disabled"):
			return "both"
		return "back" if material.shader.code.contains("cull_front") else "front"
	return "front"


static func _lets_light_through(material: Material) -> bool:
	if material is BaseMaterial3D:
		return (material.blend_mode != BaseMaterial3D.BLEND_MODE_MIX
				or material.transparency == BaseMaterial3D.TRANSPARENCY_ALPHA
				or material.transparency == BaseMaterial3D.TRANSPARENCY_ALPHA_DEPTH_PRE_PASS)
	if material is ShaderMaterial and material.shader != null:
		var code: String = material.shader.code
		return code.contains("blend_add") or code.contains("ALPHA =")
	return false
