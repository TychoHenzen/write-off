// The capture zone: the marked space in front of the bay. Its twelve edges
// glow and its faces carry a faint haze, so a pilot sees from afar where the
// space is and what lies inside it. The mesh is a box one metre on a side
// that the node stretches over the zone, so the box's size in metres comes
// from the model matrix. The edges widen with the distance to the eye, so
// they keep their thickness on screen when the pilot is far off.
shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never,
	shadows_disabled;

uniform vec3 colour : source_color = vec3(1.0, 0.65, 0.1);
uniform float edge_width = 0.8;
uniform float edge_widening = 0.008;
uniform float edge_glow = 2.0;
uniform float haze = 0.025;
uniform float pulse_speed = 0.5;

varying vec3 half_size;
varying vec3 from_middle;

void vertex() {
	half_size = 0.5 * vec3(length(MODEL_MATRIX[0].xyz),
			length(MODEL_MATRIX[1].xyz), length(MODEL_MATRIX[2].xyz));
	from_middle = VERTEX * 2.0 * half_size;
}

void fragment() {
	float reach = edge_width + edge_widening * length(VERTEX);
	vec3 near = step(half_size - abs(from_middle), vec3(reach));
	float edge = step(1.5, near.x + near.y + near.z);
	float pulse = 0.8 + 0.2 * sin(TIME * pulse_speed * TAU);
	ALBEDO = colour * (haze + edge * edge_glow * pulse);
	ALPHA = 1.0;
}
