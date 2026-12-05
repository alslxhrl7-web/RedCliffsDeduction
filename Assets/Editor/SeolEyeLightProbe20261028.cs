using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using System.Text;
public static class SeolEyeLightProbe20261028 {
 [MenuItem("Tools/RedCliffs/Seolpyeong Face/Measure Eye Light")]
 public static void Measure(){
  var t=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(x=>x.name=="Seolpyeong"&&x.Find("VarcoVisual"));
  var m=t.Find("VarcoVisual/Model"); var mesh=m.GetComponent<MeshFilter>().sharedMesh;
  var indices=mesh.GetIndices(1).Distinct().ToArray(); var normals=mesh.normals; var verts=mesh.vertices;
  var sb=new StringBuilder(); sb.AppendLine("Play="+EditorApplication.isPlaying+" EyeVertices="+indices.Length+" Fog="+RenderSettings.fog+" FogColor="+RenderSettings.fogColor+" AmbientMode="+RenderSettings.ambientMode);
  foreach(var i in indices.Where((x,k)=>k%200==0)) { var pos=m.TransformPoint(verts[i]); var n=m.TransformDirection(normals[i]).normalized; UnityEngine.Rendering.SphericalHarmonicsL2 sh; LightProbes.GetInterpolatedProbe(pos,m.GetComponent<Renderer>(),out sh); var c=new Color[1]; sh.Evaluate(new[]{n},c); sb.AppendLine("i="+i+" p="+pos.ToString("F4")+" n="+n.ToString("F4")+" SH="+c[0].ToString("F4")); }
  foreach(var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude,FindObjectsSortMode.None)) sb.AppendLine("Light="+l.name+" type="+l.type+" color="+l.color+" intensity="+l.intensity+" active="+l.enabled);
  File.WriteAllText("LocalArchive/SeolpyeongFace20261019/eye-light-measure-20261028.txt",sb.ToString());
 }
}
