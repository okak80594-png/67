Shader "Custom/PlayerShieldUI" {
Properties {
		_ColorTop ("Top Cyan", Color) = (0,1,1,0.35)
		_ColorBottom ("Bottom Cyan-Blue", Color) = (0,0.55,1,0.35)
		_ScanlineDensity ("Scanline Density", Float) = 140
		_ScanlineSpeed ("Scanline Speed", Float) = 6
		_ScanlineIntensity ("Scanline Intensity", Range(0, 1)) = 0.4
		_FlashAmount ("Impact Flash", Range(0, 1)) = 0
}
SubShader {
Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
Pass {
Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
float hash(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
v2f vert(appdata_full v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.col=v.color;return o;}
sampler2D _MainTex;float4 _ColorTop,_ColorBottom;float _ScanlineDensity,_ScanlineSpeed,_ScanlineIntensity,_FlashAmount;
fixed4 frag(v2f i):SV_Target{float4 c=lerp(_ColorBottom,_ColorTop,i.uv.y);
float s=.5+.5*sin((i.uv.y*_ScanlineDensity-_Time.y*_ScanlineSpeed)*6.2831);c.rgb*=1-s*_ScanlineIntensity;
c=lerp(c,float4(1,1,1,.85),_FlashAmount);c.a*=i.col.a;return c;}
ENDCG
} 
}
}
