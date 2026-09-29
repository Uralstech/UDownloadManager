using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Uralstech.UDownloadManager;

public sealed class SimpleTest : MonoBehaviour
{
    [SerializeField] private string _url = "https://github.com/uralstech/UDownloadManager";

    private IEnumerator Start()
    {
        string filename = $"download-test-{Guid.NewGuid():N}.html";
        string path = Path.Combine(Application.persistentDataPath, filename);
        DownloadId id;

        using (AndroidDownloadRequest request = new(_url))
        {
            request.SetTitle("UDownloadManager test");
            request.SetDestinationInExternalFilesDir(filename);
            request.SetNotificationVisibility(
                NotificationVisibility.VisibleNotifyCompleted);

            if (!DownloadManager.Instance.TryEnqueueDownload(request, out id))
            {
                Debug.LogError("FAIL: Download could not be queued.");
                yield break;
            }
        }

        DownloadFilter filter = new();
        filter.ByIds(id);

        while (true)
        {
            IReadOnlyList<Download> downloads = DownloadManager.Instance.QueryDownloads(filter);

            if (downloads.Count == 0)
            {
                Debug.LogError("FAIL: Download record is missing.");
                yield break;
            }

            AndroidDownload download = (AndroidDownload)downloads[0];
            Debug.Log(
                $"{download.Status}: " +
                $"{download.DownloadedSoFar}/{download.TotalSize} bytes");

            switch (download.Status)
            {
                case DownloadStatus.Successful:
                    {
                        FileInfo file = new(path);
                        if (file.Exists && file.Length > 0)
                            Debug.Log($"PASS: Downloaded {file.Length} bytes to {path}");
                        else
                            Debug.LogError("FAIL: Downloaded file is missing or empty.");

                        yield break;
                    }
                case DownloadStatus.Failed:
                    Debug.LogError($"FAIL: {download.FailReason}");
                    yield break;
                
                case DownloadStatus.Paused:
                    Debug.Log($"Waiting: {download.PauseReason}");
                    break;
            }

            yield return new WaitForSecondsRealtime(1f);
        }
    }
}
