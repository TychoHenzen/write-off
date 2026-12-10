// A cable's sheath that a fire melted: glossy runs of dark brown and black
// over the cable's own colour, which the mesh carries as its vertex colour.
// The runs stretch downward, the way melted plastic flows. Where the vertex
// colour's alpha is 1, as on a drip or the lip of a melted-back stretch, the
// sheath is all melt.
shader_type spatial;
render_mode cull_back;

uniform vec4 char_colour : source_color = vec4(0.025, 0.015, 0.01, 1.0);
uniform vec4 run_colour : source_color = vec4(0.24, 0.11, 0.035, 1.0);
// How many runs cross a metre, and how many times longer they run down than
// across.
uniform float scale = 7.0;
uniform float stretch = 4.0;
// Where in the noise the sheath has melted: lower melts more of it.
uniform float melt = 0.46;
// How much the cable's own colour still glows where it has not melted.
uniform float glow = 0.35;

varying vec3 local;

void vertex() {
	local = VERTEX;
}

#include "res://Game/Ship/ShipNoise.gdshaderinc"

void fragment() {
	float n = fbm(local * scale / vec3(1.0, stretch, 1.0));
	float melted = max(smoothstep(melt - 0.05, melt + 0.05, n), COLOR.a);
	vec3 spot = local * scale * 2.5 + vec3(4.1, 0.0, 7.3);
	float dark = smoothstep(0.35, 0.65, fbm(spot));
	vec3 flow = mix(run_colour.rgb, char_colour.rgb, dark);
	ALBEDO = mix(COLOR.rgb, flow, melted);
	ROUGHNESS = mix(0.6, 0.12, melted);
	SPECULAR = mix(0.4, 0.9, melted);
	CLEARCOAT = melted;
	CLEARCOAT_ROUGHNESS = 0.08;
	EMISSION = COLOR.rgb * glow * (1.0 - melted);
}
