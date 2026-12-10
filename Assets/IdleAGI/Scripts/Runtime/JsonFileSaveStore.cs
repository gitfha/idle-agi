using System;
using System.IO;
using IdleAGI.Core.Persistence;
using UnityEngine;

namespace IdleAGI.Runtime
{
    /// <summary>
    /// Saves to a JSON file in persistentDataPath. Writes go to a temp file first and the previous
    /// save is kept as a backup, so a crash mid-write can never destroy progress.
    /// </summary>
    public sealed class JsonFileSaveStore : ISaveStore
    {
        private readonly string _path;
        private readonly string _tempPath;
        private readonly string _backupPath;

        public JsonFileSaveStore(string path)
        {
            _path = path;
            _tempPath = path + ".tmp";
            _backupPath = path + ".bak";
        }

        public bool TryLoad(out SaveData data)
        {
            return TryRead(_path, out data) || TryRead(_backupPath, out data);
        }

        public void Save(SaveData data)
        {
            string json = JsonUtility.ToJson(data, prettyPrint: false);
            File.WriteAllText(_tempPath, json);

            if (File.Exists(_path))
            {
                File.Replace(_tempPath, _path, _backupPath);
            }
            else
            {
                File.Move(_tempPath, _path);
            }
        }

        public void Delete()
        {
            DeleteIfExists(_path);
            DeleteIfExists(_tempPath);
            DeleteIfExists(_backupPath);
        }

        private static bool TryRead(string path, out SaveData data)
        {
            data = null;
            if (!File.Exists(path))
            {
                return false;
            }

            try
            {
                data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                return data != null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not read save at " + path + ": " + exception.Message);
                return false;
            }
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
