using System;
using System.IO;

namespace MatrixClient.Services
{
  public class OracleService
  {



    private static string GetAvatarPath(string jid)
    {
      var name = jid.Replace("@", "").Replace(".", "");
      var fileName = $"{name}.png";
      var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MyApp", "Avatars");
      Directory.CreateDirectory(folder);
      return Path.Combine(folder, fileName);
    }
  }
}
