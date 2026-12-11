using System;
using System.IO;
using HarmonyLib;
using Playful.SuperLucky.Records;
using Playful.SuperLucky.Records.Serialization.Binary;
using Playful.SuperLucky.Storage;
using Playful.Unity.Config;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(RecordManagerStorageSerializer))]
public class RecordManagerStorageSerializer_Patches
{
    [HarmonyPatch(nameof(RecordManagerStorageSerializer.Write))]
    [HarmonyPrefix]
    public static bool Write(RecordManagerStorageSerializer __instance, RecordManager toWrite, string sourceBucket)
    {
        if (!ArchipelagoHandler.Instance.IsConnected)
            return false;
        var storageManager = TypeRegistry.Resolve<IStorageManager>();
        var memoryStream = new MemoryStream(6144);
        var writer = new BinaryWriter(memoryStream);
        __instance.SetWriter(writer);
        __instance.WriteRecordManager(toWrite, sourceBucket);
        memoryStream.Seek(0L, SeekOrigin.Begin);
        storageManager.Write($"Archipelago/{ArchipelagoHandler.Instance.Seed}_{ArchipelagoHandler.Instance.Slot}", memoryStream);
        return false;
    }
    
    [HarmonyPatch(nameof(RecordManagerStorageSerializer.Read))]
    [HarmonyPrefix]
    public static bool Read(RecordManagerStorageSerializer __instance, RecordManager toRead, string destinationBucket, Action<StreamError> onComplete)
    {
        if (!ArchipelagoHandler.Instance.IsConnected)
            return false;
        var storageManager = TypeRegistry.Resolve<IStorageManager>();
        storageManager.Read($"Archipelago/{ArchipelagoHandler.Instance.Seed}_{ArchipelagoHandler.Instance.Slot}", stream =>
        {
            __instance.StorageReadCallback(stream, toRead, destinationBucket, onComplete);
        });
        return false;
    }
    
}