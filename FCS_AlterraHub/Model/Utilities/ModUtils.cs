using System;
using System.IO;
using Newtonsoft.Json;
using ErrorEventArgs = Newtonsoft.Json.Serialization.ErrorEventArgs;

namespace FCS_AlterraHub.Model.Utilities
{
    public static class ModUtils
    {
        public static void Save<TSaveData>(TSaveData data, string fileName, string saveDirectory,
            Action onSaveComplete = null)
        {
            if (data == null)
                return;

            Directory.CreateDirectory(saveDirectory);
            string path = Path.Combine(saveDirectory, fileName);
            string staged = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            bool created = false;

            try
            {
                using (var stream = new FileStream(staged, FileMode.CreateNew))
                {
                    created = true;
                    using var file = new StreamWriter(stream);
                    using var json = new JsonTextWriter(file) { Formatting = Formatting.Indented };
                    JsonSerializer.Create(new JsonSerializerSettings
                    {
                        TypeNameHandling = TypeNameHandling.None,
                        NullValueHandling = NullValueHandling.Ignore
                    }).Serialize(json, data);
                    json.Flush();
                    stream.Flush(true);
                }

                if (File.Exists(path))
                    File.Replace(staged, path, null);
                else
                    File.Move(staged, path);
            }
            finally
            {
                if (created)
                    File.Delete(staged);
            }

            onSaveComplete?.Invoke();
        }

        internal static T ReadJsonAsset<T>(string path)
        {
            using var file = File.OpenText(path);
            using var json = new JsonTextReader(file) { MaxDepth = 64 };
            return JsonSerializer.Create(new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.None,
                MaxDepth = 64,
                CheckAdditionalContent = true
            }).Deserialize<T>(json);
        }

        private static void HandleDeserializationError(object sender, ErrorEventArgs args)
        {
            args.ErrorContext.Handled = true;
        }

        public static void LoadSaveData<TSaveData>(string fileName, string saveDirectory,
            Action<TSaveData> onSuccess) where TSaveData : new()
        {
            string path = Path.Combine(saveDirectory, fileName);
            if (!File.Exists(path))
                return;

            using var file = File.OpenText(path);
            using var json = new JsonTextReader(file) { MaxDepth = 64 };
            var serializer = JsonSerializer.Create(new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.None,
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                Error = HandleDeserializationError
            });
            TSaveData data = serializer.Deserialize<TSaveData>(json);
            if (data != null)
                onSuccess?.Invoke(data);
        }
    }
}

