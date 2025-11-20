
using System.Collections.Generic;
using System.Linq;
using MatrixClient.Models;

namespace Mythras.Library
{
  public class MythrasLibrary
  {
    private Dictionary<string, Oracle> OracleLibrary;
    //private Dictionary<string, SkillModel> SkillLibrary;
    //private Dictionary<string, Culture> CultureLibrary;
    //private Dictionary<string, Profession> ProfessionLibrary;
    //private Dictionary<string, MythrasModel> CharacterLibrary;
    public MythrasLibrary(string path)
    {

      OracleLibrary = new Dictionary<string, Oracle>();
      //SkillLibrary = new Dictionary<string, SkillModel>();
      //CultureLibrary = new Dictionary<string, Culture>();
      //ProfessionLibrary = new Dictionary<string, Profession>();
      //CharacterLibrary = new Dictionary<string, MythrasModel>();
    }


    //public List<Profession> GetProfessions()
    //{
    //  return ProfessionLibrary.Values.ToList();
    //}

    //public Profession GetProfession(string text)
    //{
    //  if (text == null)
    //  {
    //    return null;
    //  }
    //  return ProfessionLibrary[text];
    //}
    //public List<Culture> GetCultures()
    //{
    //  return CultureLibrary.Values.ToList();
    //}

    //public Culture GetCulture(string text)
    //{
    //  if (text == null)
    //  {
    //    return null;
    //  }
    //  return CultureLibrary[text];
    //}

    //public void LoadSkills(List<SkillDto> skillDtos)
    //{
    //  foreach (var dto in skillDtos)
    //  {
    //    if (Enum.TryParse(dto.Type, out SkillType myStatus))
    //    {
    //      var skill = SkillModel.CreateSkill(dto.Name, dto.Stat1, dto.Stat2, myStatus);
    //      SkillLibrary.Add(dto.Name, skill);
    //    }
    //  }
    //}

    //public void LoadCultures(List<Culture> skillDtos)
    //{
    //  foreach (var dto in skillDtos)
    //  {
    //    CultureLibrary.Add(dto.Name, dto);
    //  }
    //}

    //public void LoadProfessions(List<Profession> skillDtos)
    //{
    //  foreach (var dto in skillDtos)
    //  {
    //    ProfessionLibrary.Add(dto.Name, dto);
    //  }
    //}

    //public void LoadCharacters(List<MythrasModel> mytharsModels)
    //{
    //  foreach (var dto in mytharsModels)
    //  {
    //    CharacterLibrary.Add(dto.Id.ToString(), dto);
    //  }
    //}

    //public List<MythrasModel> GetCharacters()
    //{
    //  return CharacterLibrary.Values.ToList();
    //}

    //public List<SkillModel> GetSkills()
    //{
    //  return SkillLibrary.Values.ToList();
    //}

    public void LoadOracles(List<Oracle> skillDtos)
    {
      foreach (var dto in skillDtos)
      {
        OracleLibrary.Add(dto.Name, dto);
      }
    }

    public List<Oracle> GetOracles()
    {
      return OracleLibrary.Values.ToList();
    }

    public Oracle GetOracle(string text)
    {
      if (text == null)
      {
        return null;
      }
      return OracleLibrary[text];
    }

  }
}
