using System;
using TMPro;
using UnityEngine;

public class Notice : MonoBehaviour
{
   [SerializeField] private GameObject NotificationObject;

   private int NotificationIndex;
   public static Action<int> OnNotificationUpdateAction;
   private void OnEnable()
   {
      OnNotificationUpdateAction += UpdateNotification;
   }

   private void UpdateNotification(int value)
   {
      NotificationIndex += value;
      if(NotificationIndex == 0)
         NotificationObject.SetActive(false);
      else
         NotificationObject.SetActive(true);
   }
   private void OnDisable()
   {
      OnNotificationUpdateAction -= UpdateNotification;
   }
}
