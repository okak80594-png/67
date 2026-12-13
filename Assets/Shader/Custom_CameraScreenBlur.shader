Shader "Custom/CameraScreenBlur" {
Properties {
		_BlurAmount ("Blur Spread", Range(0, 0.02)) = 0.008
		_TintColor ("Blur Tint", Color) = (0.75,0.92,1,1)
}
SubShader {
Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
GrabPass{"_ScreenBlurTex"}
Pass {
Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex svert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
float hash(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
v2f vert(appdata_full v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.col=v.color;return o;}
float _BlurAmount;float4 _TintColor;sampler2D _ScreenBlurTex;
struct s2f{float4 pos:SV_POSITION;float4 g:TEXCOORD0;float4 col:COLOR;};
s2f svert(appdata_full v){s2f o;o.pos=UnityObjectToClipPos(v.vertex);o.g=ComputeGrabScreenPos(o.pos);o.col=v.color;return o;}
fixed4 frag(s2f i):SV_Target{float2 uv=i.g.xy/i.g.w;float3 c=0;
for(int x=-1;x<=1;x++)for(int y=-1;y<=1;y++)c+=tex2D(_ScreenBlurTex,uv+float2(x,y)*_BlurAmount).rgb;
return fixed4(c/9*_TintColor.rgb,i.col.a);}
ENDCG
} 
}
}
