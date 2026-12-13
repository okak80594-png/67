Shader "Hidden/AnalogHorror" {
Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_Grayscale ("Grayscale Amount", Range(0, 1)) = 1
		_Contrast ("Contrast", Range(0.5, 4)) = 1.8
		_Brightness ("Brightness", Range(-0.5, 0.5)) = -0.05
		_PosterizeLevels ("Posterize Color Levels", Range(2, 64)) = 16
		_NoiseIntensity ("Static Grain Intensity", Range(0, 1)) = 0.18
		_ScanlineIntensity ("Scanline Intensity", Range(0, 1)) = 0.35
		_ScanlineCount ("Scanline Count", Range(50, 1000)) = 320
		_ScanlineSpeed ("Scanline Roll Speed", Range(-20, 20)) = 3
		_VignetteIntensity ("Vignette Darkness", Range(0, 3)) = 1.4
		_VignetteSmoothness ("Vignette Smoothness", Range(0.1, 2)) = 0.6
		_Curvature ("CRT Screen Curvature", Range(0, 0.5)) = 0.08
		_ChromaticAberration ("VHS Color Bleed", Range(0, 0.03)) = 0.004
		_JitterStrength ("VHS Horizontal Glitch", Range(0, 0.05)) = 0.006
		_FlickerStrength ("Tape Flicker Strength", Range(0, 0.3)) = 0.04
		_FlickerSpeed ("Tape Flicker Speed", Range(1, 60)) = 18
		_TintColor ("Horror Tint Color", Color) = (0.9,0.9,0.95,1)
}
SubShader {

Pass {
Cull Off ZWrite Off ZTest Always
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
float hash(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
sampler2D _MainTex;float4 _TintColor;float _Grayscale,_Contrast,_Brightness,_PosterizeLevels,_NoiseIntensity,_ScanlineIntensity,_ScanlineCount,_ScanlineSpeed,_VignetteIntensity,_VignetteSmoothness,_Curvature,_ChromaticAberration,_JitterStrength,_FlickerStrength,_FlickerSpeed;
fixed4 frag(v2f_img i):SV_Target{float2 d=i.uv-.5;float2 uv=.5+d*(1+_Curvature*dot(d,d));if(any(uv<0)||any(uv>1))return fixed4(0,0,0,1);
float t=floor(_Time.y*_FlickerSpeed);uv.x+=(hash(float2(floor(uv.y*60),t))-.5)*_JitterStrength*step(.85,hash(float2(t,floor(uv.y*12))));
float3 c=float3(tex2D(_MainTex,uv+float2(_ChromaticAberration,0)).r,tex2D(_MainTex,uv).g,tex2D(_MainTex,uv-float2(_ChromaticAberration,0)).b);
c=lerp(c,dot(c,float3(.299,.587,.114)).xxx,_Grayscale);c=(c-.5)*_Contrast+.5+_Brightness;
c=floor(saturate(c)*_PosterizeLevels+.5)/_PosterizeLevels;c*=_TintColor.rgb;
c+=(hash(uv*800+frac(_Time.y*7))-.5)*_NoiseIntensity;c*=1-_ScanlineIntensity*(.5+.5*sin(uv.y*_ScanlineCount*6.2831+_Time.y*_ScanlineSpeed))*.5;
c*=saturate(1-smoothstep(.75-_VignetteSmoothness*.5,.75,length(d))*_VignetteIntensity);c*=1+(hash(t.xx)-.5)*_FlickerStrength;return fixed4(c,1);}
ENDCG
} 
}
}
