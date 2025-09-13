using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;

public class XPProgession : MonoBehaviour
{
   private XPManager xpManager;
   private EnemyHealth enemyHealth;

   private void Start()
   {
      xpManager = XPManager.Instance;
      enemyHealth = GetComponent<EnemyHealth>();
      xpManager.UpdateUI();
   }

   public void GainXP()
   {
      xpManager.AddXP(enemyHealth.xpValue);
      xpManager.UpdateUI();
   }
}
