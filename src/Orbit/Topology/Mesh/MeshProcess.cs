// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Orbit.Topology;

namespace Orbit.Topology.Mesh;

internal class MeshProcess : IHostedService
{
    private readonly MeshTopologyOptions _meshTopologyOptions;
    private readonly IGlobalBuffer _globalBuffer;
    private readonly ServiceMeshStorage _serviceMeshStorage;
    private readonly CancellationTokenSource _cancellationTokenSource;
    private readonly ILocalHandlersStorage _localHandlersStorage;
    private Task? _task;
    private readonly object _lock = new();
    public MeshProcess(IOptions<MeshTopologyOptions> meshTopologyOptions, IGlobalBuffer globalBuffer, ServiceMeshStorage serviceMeshStorage, ILocalHandlersStorage localHandlersStorage)
    {
        _meshTopologyOptions = meshTopologyOptions.Value;
        _globalBuffer = globalBuffer;
        _serviceMeshStorage = serviceMeshStorage;
        _cancellationTokenSource = new CancellationTokenSource();
        _localHandlersStorage = localHandlersStorage;
    }

    internal static bool Stated { get; private set; }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var requests = _localHandlersStorage.GetAllAvailableRequests();
        var node = new MeshNode(
           _meshTopologyOptions.ExternalUrl.ToString(),
               _meshTopologyOptions.NodeType)
        {
            Handlers = requests.ToHashSet(),
                Tier = _meshTopologyOptions.Tier,
        };

        if (_meshTopologyOptions.NodeType == MeshNodeType.Cluster)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromSeconds(_meshTopologyOptions.TimeoutSeconds);
                var isAvailable = false;

                for (var i = 0; i < 3; i++)
                {
                    try
                    {
                        var response = await httpClient.GetAsync(_meshTopologyOptions.HubUrl);
                        isAvailable = true;
                        break;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }
                }
                if (isAvailable == false)
                {
                    throw new InvalidOperationException("Хаб не доступен. Получение топологии не возможно");
                }
            }

            _globalBuffer.Subscribe($"mesh-updated-{_meshTopologyOptions.HubName}", () =>
            {
                var mesh = _globalBuffer.GetValue<ServiceMesh>($"mesh-{_meshTopologyOptions.HubName}");

                _serviceMeshStorage.Reset(mesh);
            });

            _globalBuffer.PublishMessage($"mesh-update-{_meshTopologyOptions.HubName}", node);
        }
        else
        {
            var mesh = _globalBuffer.GetValue<ServiceMesh>($"mesh-{_meshTopologyOptions.HubName}");
            if (mesh != null)
            {
                _serviceMeshStorage.Reset(mesh!);
            }
            else
            {
                _serviceMeshStorage.Reset(new ServiceMesh()
                {
                    Nodes = [node]
                });
            }

            _globalBuffer.Subscribe<MeshNode>($"mesh-update-{_meshTopologyOptions.HubName}", (node) =>
            {
                _serviceMeshStorage.UpsertNode(node);
                UpdateMesh();
            });

            _task = Task.Run(async () =>
            {
                while (_cancellationTokenSource.IsCancellationRequested == false)
                {
                    await Task.Delay(3000);

                    var unavailableNodes = await _serviceMeshStorage.CheckNodesAsync(_meshTopologyOptions.TimeoutSeconds);
                    if (unavailableNodes.Count > 0)
                    {
                        _serviceMeshStorage.RemoveNodes(unavailableNodes);

                        UpdateMesh();
                    }
                }
            });
        }
        Stated = true;
    }

    public void UpdateMesh()
    {
        lock (_lock)
        {
            _globalBuffer.SetValue($"mesh-{_meshTopologyOptions.HubName}", _serviceMeshStorage.Mesh);
            _globalBuffer.PublishMessage($"mesh-updated-{_meshTopologyOptions.HubName}", new { });
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _cancellationTokenSource.Cancel();
        return Task.CompletedTask;
    }
}

