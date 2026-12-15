using System.Collections.Generic;
using LastArk.Data.Runtime;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 출신 세계 하나의 이름 목록. 이 세계 출신 영웅의 이름·국가를 여기서 뽑는다.
    /// DisplayName = 세계 이름.
    /// </summary>
    [CreateAssetMenu(fileName = "NameTable", menuName = "LastArk/Definitions/Name Table (이름표)")]
    public sealed class NameTableDef : DefinitionBase
    {
        [Tooltip("이 세계의 국가 이름들")]
        [SerializeField] private List<string> countries = new List<string>();

        [SerializeField] private List<string> maleNames = new List<string>();
        [SerializeField] private List<string> femaleNames = new List<string>();
        [SerializeField] private List<string> familyNames = new List<string>();

        [Tooltip("체크: \"성 이름\" 순서(예: 백진혁) / 해제: \"이름 성\" 순서(예: 에런 그레이)")]
        [SerializeField] private bool familyNameFirst;

        public IReadOnlyList<string> Countries => countries;
        public IReadOnlyList<string> FamilyNames => familyNames;

        public IReadOnlyList<string> GetGivenNames(Gender gender)
        {
            return gender == Gender.Male ? maleNames : femaleNames;
        }

        public string FormatName(string givenName, string familyName)
        {
            if (string.IsNullOrEmpty(familyName))
            {
                return givenName;
            }

            return familyNameFirst ? familyName + givenName : givenName + " " + familyName;
        }

#if UNITY_EDITOR
        public void EditorSetup(bool familyFirst, string[] countryNames, string[] males, string[] females,
            string[] families)
        {
            familyNameFirst = familyFirst;
            countries = new List<string>(countryNames);
            maleNames = new List<string>(males);
            femaleNames = new List<string>(females);
            familyNames = new List<string>(families);
        }
#endif
    }
}
