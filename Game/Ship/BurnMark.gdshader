// A fire's mark drawn over a part's own surface: soot that blackens it in streaks,
// or insulation charred and melted back to the copper in places. The pattern
// follows the mesh's own corners, so it moves with the part and its slices.
shader_type spatial;
render_mode blend_mix, depth_draw_never, cull_back;

uniform vec4 soot : source_color = vec4(0.03, 0.025, 0.02, 1.0);
uniform vec4 copper : source_color = vec4(0.9, 0.48, 0.2, 1.0);
// How many blotches run across a metre, and how many times longer they run up
// a wall than across it.
uniform float scale = 2.0;
uniform float stretch = 1.0;
// How dark the surface is at least, between the blotches.
uniform float cover : hint_range(0.0, 1.0) = 0.5;
// Where in the noise the mark turns solid, and where it is burnt through to
// bare copper. Above 1 it never is.
uniform float solid = 0.5;
uniform float bare = 2.0;
// How brightly bare copper catches the light of the bay.
uniform float shine = 0.3;

varying vec3 local;

void vertex() {
	local = VERTEX;
}

#include "res://Game/Ship/ShipNoise.gdshaderinc"

void fragment() {
	float n = fbm(local * scale / vec3(1.0, stretch, 1.0));
	float burnt = smoothstep(solid - 0.15, solid + 0.05, n);
	float through = smoothstep(bare, bare + 0.03, n);
	ALBEDO = mix(soot.rgb, copper.rgb, through);
	METALLIC = through;
	ROUGHNESS = mix(0.95, 0.35, through);
	SPECULAR = mix(0.1, 0.5, through);
	EMISSION = copper.rgb * through * shine;
	ALPHA = max(cover, burnt);
}
