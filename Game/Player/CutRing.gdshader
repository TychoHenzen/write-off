// The cutter's mark on a joint it will cut: a dashed ring round the joint, turned to face the view and drawn over the
// parts in front of it, edged dark. The dashes run round it, and the ring fills in solid, clockwise from the top,
// while the use key is held.
shader_type spatial;
render_mode unshaded, cull_disabled, shadows_disabled, depth_test_disabled;

uniform vec4 color : source_color = vec4(0.15, 0.85, 1.0, 1.0);
uniform vec4 cut_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec4 edge_color : source_color = vec4(0.02, 0.02, 0.03, 1.0);
// The inner radius, as a share of the outer one.
uniform float inner = 0.75;
uniform float dashes = 12.0;
// The share of each dash's turn that it takes.
uniform float duty = 0.6;
// How fast the dashes run round, in turns per second.
uniform float march = 0.05;
// The dark edge inside and outside, as a share of the ring's width.
uniform float edge = 0.25;
// How strongly a gap between dashes shows, so the whole ring reads at a glance.
uniform float gap_alpha = 0.35;

// Set per draw: how much of the cut is done, from 0 to 1.
instance uniform float progress = 0.0;

void vertex() {
	// Keep the mesh's place, but turn it to face the view.
	MODELVIEW_MATRIX = VIEW_MATRIX * mat4(INV_VIEW_MATRIX[0], INV_VIEW_MATRIX[1], INV_VIEW_MATRIX[2], MODEL_MATRIX[3]);
	MODELVIEW_NORMAL_MATRIX = mat3(MODELVIEW_MATRIX);
}

void fragment() {
	vec2 p = UV * 2.0 - 1.0;
	float r = length(p);
	float soft = fwidth(r);
	float shape = smoothstep(1.0, 1.0 - soft, r) * smoothstep(inner, inner + soft, r);
	float turn = fract(atan(p.x, -p.y) / TAU + 1.0);
	float across = (r - inner) / (1.0 - inner);
	bool cut = turn < progress;
	bool lit = fract((turn - TIME * march) * dashes) < duty;
	vec3 fill = cut ? cut_color.rgb : color.rgb;
	ALBEDO = across < edge || across > 1.0 - edge ? edge_color.rgb : fill;
	ALPHA = shape * (cut || lit ? 1.0 : gap_alpha);
}
