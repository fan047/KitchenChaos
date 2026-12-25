using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCounter : BaseCounter
{

    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    public override void Interact(Player player)
    {
        if(!HasKitchenObject())
        {
            // 这里没有厨房对象
            if(player.HasKitchenObject())
            {
                //玩家拿着物体
                player.GetKitchenObject().SetKitchenObjectParent(this);
            }
            else
            {
                //玩家没拿物体
            }
        }
        else
        {
            // 这里有厨房物体
            if (player.HasKitchenObject())
            {
                // 玩家拿着物体
                if(player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    // 玩家拿着盘子
                    if(plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO()))
                    {
                        GetKitchenObject().DestroySelf();
                    }
                }
                else
                {
                    // 玩家没拿盘子
                    if(GetKitchenObject().TryGetPlate(out plateKitchenObject))
                    {
                        // ClearCounter有盘子
                        if(plateKitchenObject.TryAddIngredient(player.GetKitchenObject().GetKitchenObjectSO()))
                        {
                            player.GetKitchenObject().DestroySelf();
                        }
                    }
                } 
            }
            else
            {
                // 玩家没拿物体
                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
        
    }
    
}
