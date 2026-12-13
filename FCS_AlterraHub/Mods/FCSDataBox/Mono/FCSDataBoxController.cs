using FCS_AlterraHub.Helpers;
using UnityEngine;

namespace FCS_AlterraHub.Mods.FCSDataBox.Mono
{
    internal class FCSDataBoxController : MonoBehaviour
    {
        private BlueprintHandTarget _bluePrintDataBox;
        private string _id;
        private bool _isInitalized;
        private bool _fromSave;

        private void Start()
        {
            _bluePrintDataBox = gameObject.GetComponent<BlueprintHandTarget>();
            StartCoroutine(SpawnHelper.SpawnUWEPrefab(UWEPrefabID.DataBoxLight, transform));
            InvokeRepeating(nameof(CheckIfUnlocked),1f,1f);
        }

        private void CheckIfUnlocked()
        {
            if (_bluePrintDataBox.unlockTechType != TechType.None && KnownTech.Contains(_bluePrintDataBox.unlockTechType))
            {
                _bluePrintDataBox.used = true;
                _bluePrintDataBox.Start();
                CancelInvoke(nameof(CheckIfUnlocked));
            }
        }
    }
}
