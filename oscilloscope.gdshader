shader_type canvas_item;

// filter_linear is required to interpolate states, 
// allowing derivatives (fwidth) to calculate steep vertical slopes.
uniform sampler2D signal_data : filter_linear;

uniform float line_thickness = 2.0;
uniform vec4 line_color : source_color = vec4(0.0, 1.0, 0.0, 1.0);
uniform float amplitude = 0.8; 

void fragment() {
    float signal_value = texture(signal_data, vec2(UV.x, 0.5)).r;
    
    // Centers the signal
    float wave = (signal_value - 0.5) * amplitude + 0.5;
    float dist = UV.y - wave;
    
    // Calculates the ratio of UV space to screen pixels
    float uv_pixels_y = fwidth(UV.y);
    
    // Converts UV distance to physical pixel distance
    float dist_px = dist / uv_pixels_y;
    
    // Calculates the wave derivative in pixel space
    float dy_px = fwidth(wave) / uv_pixels_y;
    
    // Pythagorean theorem to find the true orthogonal distance
    // sqrt(1.0 + dy^2) prevents division by zero on horizontal segments
    float true_dist = abs(dist_px) / sqrt(1.0 + dy_px * dy_px);
    
    // Anti-aliasing
    float alpha = 1.0 - smoothstep(line_thickness - 1.0, line_thickness + 1.0, true_dist);
    
    COLOR = vec4(line_color.rgb, alpha * line_color.a);
}