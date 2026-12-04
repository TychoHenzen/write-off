// The cutter's mark along a slice: a dashed line lying flat on the plate, edged dark so it shows on a lit plate as
// well as a dark one. The dashes march along it, and the part already cut fills in solid while the use key is held,
// so the player sees the cut run along the line.
shader_type spatial;
render_mode unshaded, cull_disabled, shadows_disabled;

uniform vec4 color : source_color = vec4(0.15, 0.85, 1.0, 1.0);
uniform vec4 cut_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec4 edge_color : source_color = vec4(0.02, 0.02, 0.03, 1.0);
// The length of one dash and the gap after it, in metres, and the share of that the dash takes.
uniform float dash = 0.15;
uniform float duty = 0.6;
// How fast the dashes march along the line, in metres per second.
uniform float march = 0.2;
// The dark edge on each side, as a share of the line's half width.
uniform float edge = 0.3;
// How strongly a gap between dashes shows, so the whole line reads at a glance.
uniform float gap_alpha = 0.35;

// Set per draw: the line's length in metres, and how much of the cut is done, from 0 to 1.
instance uniform float span = 1.0;
instance uniform float progress = 0.0;

void fragment() {
	float along = UV.x * span;
	float side = abs(UV.y - 0.5) * 2.0;
	bool cut = UV.x < progress;
	bool lit = fract((along - TIME * march) / dash) < duty;
	vec3 fill = cut ? cut_color.rgb : color.rgb;
	ALBEDO = side > 1.0 - edge ? edge_color.rgb : fill;
	ALPHA = cut || lit ? 1.0 : gap_alpha;
}
