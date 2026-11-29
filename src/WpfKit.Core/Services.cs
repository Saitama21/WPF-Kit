using System.IO;
using System.Text.Json;
namespace WpfKit.Core;
public sealed class JsonStore<T> where T:class
{
    private readonly string path;
    private readonly object gate=new();
    public JsonStore(string path)=>this.path=Path.GetFullPath(path);
    public T Load(Func<T> fallback)
    {
        lock(gate)return File.Exists(path)?JsonSerializer.Deserialize<T>(File.ReadAllText(path))??throw new InvalidDataException("Empty JSON state"):fallback();
    }
    public void Save(T value)
    {
        lock(gate){
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{
                File.WriteAllText(tmp,JsonSerializer.Serialize(value,new JsonSerializerOptions{WriteIndented=true}));
                File.Move(tmp,path,true);
            }finally{if(File.Exists(tmp))File.Delete(tmp);}
        }
    }
}
public static class Diagnostics
{
    private static readonly object Gate=new();
    public static void Append(string path,string message)
    {
        lock(Gate){
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            File.AppendAllText(path,$"{DateTimeOffset.Now:O} {message}{Environment.NewLine}");
        }
    }
}