using System.IO;
using _Project.Develop.Runtime.Infrastructure.Repository;
using UnityEditor;
using UnityEngine;

namespace _Project.Develop.Editor
{
    public class DeleteSavesMenu
    {
        private const string MENU_PATH = "Tools/HitTheMole/DeleteSaves";

        [MenuItem(MENU_PATH)]
        private static void DeleteSaves()
        {
            string folderPath = LocalDataRepository.FolderPath;

            if (Directory.Exists(folderPath) == false)
            {
                Debug.Log($"No saves to delete: {folderPath}");
                return;
            }

            if (EditorUtility.DisplayDialog("Delete saves", $"Delete all saves in\n{folderPath}?", "Delete", "Cansel"))
                return;
            
            Directory.Delete(folderPath, true);
            Debug.Log($"Deleted saves: {folderPath}");
        }
    }
}