shader_type canvas_item;

// filter_nearest is mandatory to read exact discrete states
uniform sampler2D signal_data : filter_nearest;

uniform float line_thickness = 2.0;
uniform vec4 line_color : source_color = vec4(0.0, 1.0, 0.0, 1.0);
uniform float amplitude = 0.8;
uniform int buffer_size = 512;

float get_wave(float x) {
    float val = texture(signal_data, vec2(x, 0.5)).r;
    return (val - 0.5) * amplitude + 0.5;
}

// Calculates the shortest distance between point p and line segment a-b
float sd_segment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void fragment() {
    float texel_size = 1.0 / float(buffer_size);
    
    // Finds current, previous and next sample points
    float x1 = floor(UV.x / texel_size) * texel_size;
    float x0 = x1 - texel_size;
    float x2 = x1 + texel_size;
    
    // Offset by half texel to sample the center of the data point
    vec2 p0 = vec2(x0, get_wave(x0 + texel_size * 0.5));
    vec2 p1 = vec2(x1, get_wave(x1 + texel_size * 0.5));
    vec2 p2 = vec2(x2, get_wave(x2 + texel_size * 0.5));
    
    // Convert UV coordinates to physical pixel dimensions
    vec2 scale = vec2(1.0 / max(fwidth(UV.x), 0.0001), 1.0 / max(fwidth(UV.y), 0.0001));
    
    vec2 pixel_pos = UV * scale;
    vec2 pixel_p0 = p0 * scale;
    vec2 pixel_p1 = p1 * scale;
    vec2 pixel_p2 = p2 * scale;
    
    // Calculates distance to the previous segment and next segment
    float dist1 = sd_segment(pixel_pos, pixel_p0, pixel_p1);
    float dist2 = sd_segment(pixel_pos, pixel_p1, pixel_p2);
    
    // Extracts the closest distance to any part of the signal curve
    float dist = min(dist1, dist2);
    
    float alpha = 1.0 - smoothstep(line_thickness - 1.0, line_thickness + 1.0, dist);
    
    COLOR = vec4(line_color.rgb, alpha * line_color.a);
}