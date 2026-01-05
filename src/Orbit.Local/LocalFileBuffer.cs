// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using System.Collections.Concurrent;
using System.Text.Json;
using Orbit.Topology.Mesh;

namespace Orbit.Local;

internal class LocalFileBuffer : IGlobalBuffer, IDisposable
{
    private readonly string _baseDirectory;
    private readonly string _channelsDirectory;
    private readonly ConcurrentDictionary<string, FileSystemWatcher> _watchers = new();
    private readonly ConcurrentDictionary<string, List<Action>> _subscriptions = new();
    private readonly ConcurrentDictionary<string, List<object>> _typedSubscriptions = new();
    private readonly object _lock = new();
    private bool _disposed;

    public LocalFileBuffer(LocalFileBufferOptions options)
    {
        _baseDirectory = Path.Combine(options.BaseDirectory, "Orbit.LocalBuffer");
        _channelsDirectory = Path.Combine(_baseDirectory, "channels");
        Directory.CreateDirectory(_baseDirectory);
        Directory.CreateDirectory(_channelsDirectory);
    }

    public void PublishMessage<T>(string channel, T message)
    {
        var json = JsonSerializer.Serialize(message);
        PublishMessageInternal(channel, json);
    }

    public void Subscribe<T>(string channel, Action<T> handler)
    {
        lock (_lock)
        {
            if (!_typedSubscriptions.ContainsKey(channel))
            {
                _typedSubscriptions[channel] = new List<object>();
            }
            _typedSubscriptions[channel].Add(handler);
        }

        StartWatcherIfNeeded(channel, (data) =>
        {
            try
            {
                var obj = JsonSerializer.Deserialize<T>(data);
                if (obj != null)
                {
                    handler(obj);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deserializing message on channel {channel}: {ex.Message}");
            }
        });
    }

    public void Subscribe(string channel, Action handler)
    {
        lock (_lock)
        {
            if (!_subscriptions.ContainsKey(channel))
            {
                _subscriptions[channel] = new List<Action>();
            }
            _subscriptions[channel].Add(handler);
        }

        StartWatcherIfNeeded(channel, (data) => handler());
    }

    public T? GetValue<T>(string key)
    {
        var filePath = GetKeyFilePath(key);
        if (!File.Exists(filePath)) return default;

        try
        {
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<T>(json);
        }
        catch
        {
            return default;
        }
    }

    public void SetValue<T>(string key, T value)
    {
        var filePath = GetKeyFilePath(key);
        var json = JsonSerializer.Serialize(value);
        File.WriteAllText(filePath, json);
    }

    private string GetKeyFilePath(string key)
    {
        var safeKey = string.Join("_", key.Split(Path.GetInvalidFileNameChars()));
        return Path.Combine(_baseDirectory, $"kv_{safeKey}.json");
    }

    private string GetChannelDirectory(string channel)
    {
        var safeChannel = string.Join("_", channel.Split(Path.GetInvalidFileNameChars()));
        var dir = Path.Combine(_channelsDirectory, safeChannel);
        Directory.CreateDirectory(dir);
        return dir;
    }

    private void PublishMessageInternal(string channel, string message)
    {
        try
        {
            var channelDir = GetChannelDirectory(channel);
            var messageFile = Path.Combine(channelDir, $"{Guid.NewGuid()}.msg");
            File.WriteAllText(messageFile, message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error publishing message to channel {channel}: {ex.Message}");
        }
    }

    private void StartWatcherIfNeeded(string channel, Action<string> messageHandler)
    {
        if (_watchers.ContainsKey(channel))
            return;

        var channelDir = GetChannelDirectory(channel);

        var watcher = new FileSystemWatcher(channelDir, "*.msg")
        {
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,
            EnableRaisingEvents = true
        };

        watcher.Created += (sender, e) =>
        {
            Task.Run(() =>
            {
                // Ждём пока файл станет доступен
                for (int attempt = 0; attempt < 5; attempt++)
                {
                    try
                    {
                        if (File.Exists(e.FullPath))
                        {
                            var content = File.ReadAllText(e.FullPath);

                            // Вызываем подписки
                            lock (_lock)
                            {
                                if (_subscriptions.ContainsKey(channel))
                                {
                                    foreach (var handler in _subscriptions[channel])
                                        Task.Run(() => handler());
                                }
                            }

                            messageHandler(content);

                            // Удаляем обработанный файл
                            try { File.Delete(e.FullPath); } catch { }
                        }
                        break;
                    }
                    catch (IOException)
                    {
                        Thread.Sleep(50);
                    }
                }
            });
        };

        _watchers[channel] = watcher;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        foreach (var watcher in _watchers.Values)
            watcher.Dispose();

        _watchers.Clear();

        try
        {
            if (Directory.Exists(_baseDirectory))
                Directory.Delete(_baseDirectory, true);
        }
        catch
        {
            // ignore
        }
    }
}

public class LocalFileBufferOptions
{
    public string BaseDirectory { get; set; }
}
