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

float hash(vec3 p) {
	p = fract(p * 0.3183099 + 0.1);
	p *= 17.0;
	return fract(p.x * p.y * p.z * (p.x + p.y + p.z));
}

float noise(vec3 x) {
	vec3 i = floor(x);
	vec3 f = fract(x);
	f = f * f * (3.0 - 2.0 * f);
	float near = mix(
		mix(hash(i), hash(i + vec3(1.0, 0.0, 0.0)), f.x),
		mix(hash(i + vec3(0.0, 1.0, 0.0)), hash(i + vec3(1.0, 1.0, 0.0)), f.x),
		f.y);
	float far = mix(
		mix(hash(i + vec3(0.0, 0.0, 1.0)), hash(i + vec3(1.0, 0.0, 1.0)), f.x),
		mix(hash(i + vec3(0.0, 1.0, 1.0)), hash(i + vec3(1.0, 1.0, 1.0)), f.x),
		f.y);
	return mix(near, far, f.z);
}

float fbm(vec3 p) {
	float sum = 0.0;
	float amp = 0.5;
	for (int octave = 0; octave < 4; octave++) {
		sum += amp * noise(p);
		p = p * 2.03 + vec3(1.7, 9.2, 3.1);
		amp *= 0.5;
	}
	return sum;
}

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
