using UnityEngine;
using Dreamteck.Splines;
using DG.Tweening;

[RequireComponent(typeof(Collider))]
public class HoleController : MonoBehaviour
{
    [Header("Path")]
    [SerializeField] private SplineComputer _pathSpline;
    [SerializeField] private SplineFollower _follower;

    [Header("Move-in tween")]
    [SerializeField] private float _moveToPathDuration = 0.3f;
    [SerializeField] private Ease _moveEase = Ease.OutQuad;

    [Header("Tray (test - kéo tay trong Inspector)")]
    [SerializeField] private Transform _trayPosition;
    [SerializeField] private float _moveToTrayDuration = 0.3f;
    [SerializeField] private Ease _trayEase = Ease.InOutQuad;

    private bool _isBusy;
    private bool _isResolved; // đang trên đường về tray / đang chờ tại tray sau khi resolve

    private void Awake()
    {
        _follower.follow = false;
    }

    private void OnEnable()
    {
        _follower.onEndReached += HandleEndReached;
    }

    private void OnDisable()
    {
        _follower.onEndReached -= HandleEndReached;
    }

    private void OnMouseDown()
    {
        if (_isBusy || _isResolved) return;
        StartMoveToPath();
    }

    private void StartMoveToPath()
    {
        _isBusy = true;

        SplineSample startSample = _pathSpline.Evaluate(0.0);
        transform.DOMove(startSample.position, _moveToPathDuration)
            .SetEase(_moveEase)
            .OnComplete(OnReachedPathStart);
    }

    private void OnReachedPathStart()
    {
        _follower.spline = _pathSpline;
        _follower.RebuildImmediate();
        _follower.SetPercent(0.0);
        _follower.follow = true;
        _isBusy = false;
    }

    private void HandleEndReached(double percent)
    {
        if (_isResolved) return;
        MoveToTray();
    }

    private void MoveToTray()
    {
        _isResolved = true;
        _follower.follow = false;

        transform.DOMove(_trayPosition.position, _moveToTrayDuration)
            .SetEase(_trayEase)
            .OnComplete(OnReachedTray);
    }

    private void OnReachedTray()
    {
        _isResolved = false; // cho phép tap lại để lặp vòng: tray -> path -> tray
    }
}