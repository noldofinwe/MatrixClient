using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Avalonia.Platform;
using MatrixClient.Models;

namespace MatrixClient.Services
{
  internal class FileService
  {

    //public static void SaveFile(MythrasModel model)
    //{
    //  var basePath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    //  var path = $"{basePath}/Realms/Data/Characters/{model.Id}.json";
    //  var test = JsonSerializer.Serialize(model);
    //  var filestream = File.OpenWrite(path);
    //  using var streamWriter = new StreamWriter(filestream);
    //  // Write some content to the file.
    //  streamWriter.Write(test);
    //}


    //internal static List<Profession> LoadProfessions()
    //{

    //  var list = new List<Profession>();

    //  var assets = AssetLoader.GetAssets(new Uri("avares://RealmsRPG/Assets/Data/Professions/"), null);

    //  foreach (var asset in assets)
    //  {
    //    using (var stream = AssetLoader.Open(asset))
    //    {
    //      using var streamWriter = new StreamReader(stream);
    //      // Write some content to the file.
    //      var result = streamWriter.ReadToEnd();

    //      var culture = JsonSerializer.Deserialize<Profession>(result);

    //      if (culture != null)
    //        list.Add(culture);
    //    }
    //  }

    //  return list;
    //}
    //internal static List<Culture> LoadCultures()
    //{
    //  var list = new List<Culture>();

    //  var assets = AssetLoader.GetAssets(new Uri("avares://RealmsRPG/Assets/Data/Cultures/"), null);

    //  foreach (var asset in assets)
    //  {
    //    using (var stream = AssetLoader.Open(asset))
    //    {
    //      using var streamWriter = new StreamReader(stream);
    //      // Write some content to the file.
    //      var result = streamWriter.ReadToEnd();

    //      var culture = JsonSerializer.Deserialize<Culture>(result);

    //      list.Add(culture);
    //    }
    //  }

    //  return list;
    //}


    //internal static List<SkillDto> LoadSkills()
    //{
    //  var assets = AssetLoader.GetAssets(new Uri("avares://RealmsRPG/Assets/Data/Skills/"), null);

    //  var list = new List<SkillDto>();
    //  foreach (var asset in assets)
    //  {
    //    using (var stream = AssetLoader.Open(asset))
    //    {
    //      using var streamWriter = new StreamReader(stream);
    //      // Write some content to the file.
    //      var result = streamWriter.ReadToEnd();

    //      var skills = JsonSerializer.Deserialize<SkillsDto>(result);

    //      list.AddRange(skills.Skills);
    //    }
    //  }

    //  return list;
    //}

    //internal static List<MythrasModel> LoadCharacters()
    //{
    //  var basePath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

    //  var list = new List<MythrasModel>();
    //  if (!Directory.Exists($"{basePath}/Realms/Data/Characters"))
    //  {
    //    Directory.CreateDirectory($"{basePath}/Realms/Data/Characters");
    //  }
    //  var files = Directory.GetFiles($"{basePath}/Realms/Data/Characters");
    //  foreach (var file in files)
    //  {
    //    list.Add(LoadCharacter(file));
    //  }

    //  return list;
    //}


    //private static MythrasModel LoadCharacter(string path)
    //{
    //  var filestream = File.OpenRead(path);
    //  using var streamWriter = new StreamReader(filestream);
    //  // Write some content to the file.
    //  var result = streamWriter.ReadToEnd();

    //  return JsonSerializer.Deserialize<MythrasModel>(result);

    //}

    internal static List<Oracle> LoadOracles()
    {

      var list = new List<Oracle>();

      var assets = AssetLoader.GetAssets(new Uri("avares://MatrixClient/Assets/Data/Oracles/"), null);

      foreach (var asset in assets)
      {
        using (var stream = AssetLoader.Open(asset))
        {
          using var streamWriter = new StreamReader(stream);
          // Write some content to the file.
          var result = streamWriter.ReadToEnd();

          var culture = JsonSerializer.Deserialize<Oracle>(result);

          if (culture != null)
            list.Add(culture);
        }
      }
      return list;
    }
  }
}
