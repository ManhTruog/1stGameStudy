using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerMovement : ManhMonoBehaviour
{
    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    protected override void LoadComponents()
    {
        this._playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
    }

    
    protected override void FixedUpdate()
    {
        Vector2 nextPosition = _playerCtrl.Rb.position + Vector2.right * 2f * Time.fixedDeltaTime;

        _playerCtrl.Rb.MovePosition(nextPosition);
    }
}
