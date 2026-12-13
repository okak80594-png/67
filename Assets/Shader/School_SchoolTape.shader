Shader "School/SchoolTape"{Properties{_MainTex("Camera image",2D)="white"{}}SubShader{
Pass{Cull Off ZWrite Off ZTest Always
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
float hash(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
sampler2D _MainTex,_CameraMotionVectorsTexture;float4 _Tape,_Track,_Rush,_MainTex_TexelSize;
float3 tape(float2 uv){float t=floor(_Track.z*8);if(hash(float2(t,3))<_Track.x){float band=step(abs(uv.y-hash(float2(t,7))),.035);uv.x+=band*(hash(float2(t,11))-.5)*2*_Track.y*_MainTex_TexelSize.x;}
float o=_Tape.z*_MainTex_TexelSize.x;float3 c=float3(tex2D(_MainTex,uv+float2(o,0)).r,tex2D(_MainTex,uv).g,tex2D(_MainTex,uv-float2(o,0)).b);
c+=(hash(uv*700+frac(_Time.y*9))-.5)*_Tape.x;c*=1-_Tape.y*step(.5,frac(uv.y*240));c*=1-_Tape.w*smoothstep(.35,.8,length(uv-.5));return c;}
fixed4 frag(v2f_img i):SV_Target{return fixed4(tape(i.uv),1);}
ENDCG}
Pass{Cull Off ZWrite Off ZTest Always
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
float hash(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
sampler2D _MainTex,_CameraMotionVectorsTexture;float4 _Tape,_Track,_Rush,_MainTex_TexelSize;
float3 tape(float2 uv){float t=floor(_Track.z*8);if(hash(float2(t,3))<_Track.x){float band=step(abs(uv.y-hash(float2(t,7))),.035);uv.x+=band*(hash(float2(t,11))-.5)*2*_Track.y*_MainTex_TexelSize.x;}
float o=_Tape.z*_MainTex_TexelSize.x;float3 c=float3(tex2D(_MainTex,uv+float2(o,0)).r,tex2D(_MainTex,uv).g,tex2D(_MainTex,uv-float2(o,0)).b);
c+=(hash(uv*700+frac(_Time.y*9))-.5)*_Tape.x;c*=1-_Tape.y*step(.5,frac(uv.y*240));c*=1-_Tape.w*smoothstep(.35,.8,length(uv-.5));return c;}
fixed4 frag(v2f_img i):SV_Target{float2 d=i.uv-.5;float2 mv=tex2D(_CameraMotionVectorsTexture,i.uv).xy*_Rush.z;float3 c=0;
for(int k=0;k<5;k++){float f=k/4.0;c+=tex2D(_MainTex,i.uv-d*_Rush.x*f-mv*(f-.5)+float2((f-.5)*_Rush.y*abs(d.x)*2*_MainTex_TexelSize.x,0)).rgb;}
c/=5;c+=(hash(i.uv*700+frac(_Time.y*9))-.5)*.05;return fixed4(lerp(c,1,_Rush.w),1);}
ENDCG}
Pass{Cull Off ZWrite Off ZTest Always
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
float hash(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
sampler2D _MainTex,_CameraMotionVectorsTexture;float4 _Tape,_Track,_Rush,_MainTex_TexelSize;
float3 tape(float2 uv){float t=floor(_Track.z*8);if(hash(float2(t,3))<_Track.x){float band=step(abs(uv.y-hash(float2(t,7))),.035);uv.x+=band*(hash(float2(t,11))-.5)*2*_Track.y*_MainTex_TexelSize.x;}
float o=_Tape.z*_MainTex_TexelSize.x;float3 c=float3(tex2D(_MainTex,uv+float2(o,0)).r,tex2D(_MainTex,uv).g,tex2D(_MainTex,uv-float2(o,0)).b);
c+=(hash(uv*700+frac(_Time.y*9))-.5)*_Tape.x;c*=1-_Tape.y*step(.5,frac(uv.y*240));c*=1-_Tape.w*smoothstep(.35,.8,length(uv-.5));return c;}
fixed4 frag(v2f_img i):SV_Target{float r=length(i.uv-.5)*2;float a=smoothstep(1,.55,r)*(.8+.2*smoothstep(.45,0,r));return fixed4(a,a,a,a);}
ENDCG}
}}
