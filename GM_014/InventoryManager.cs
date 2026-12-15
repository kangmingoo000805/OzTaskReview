using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    string[] inventory = new string[5];
    string[] fieldItems = { "물약", "녹슨 검", "금화", "독사과", "방패" };
    int fieldIndex = 0;

    void Start()
    {
        for (int i = 0; i < inventory.Length; i++)
        {
            inventory[i] = "비어있음";
        }
    }

    void Update()
    {
        // I - 인벤토리

        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log("===== 인벤토리 상태 =====");

            for (int i = 0; i < inventory.Length; i++)
            {
                Debug.Log("[" + (i + 1) + "번 슬롯] : " + inventory[i]);
            }
        }

        // G - 아이템 획득


        if (Input.GetKeyDown(KeyCode.G))
        {

            bool foundEmptySlot = false;

            

            for (int i = 0; i < inventory.Length; i++)
            {


                if (inventory[i] == "비어있음")
                {

                    foundEmptySlot = true;


                    if (fieldIndex >= fieldItems.Length)
                    {

                        Debug.Log("필드에 더 이상 아이템이 없습니다.");
                        break;
                    }



                    inventory[i] = fieldItems[fieldIndex];
                    Debug.Log(inventory[i] + "(을)를 주웠습니다!");
                    fieldIndex++;
                    break;




                }



            }


            if (!foundEmptySlot) Debug.Log("가방이 가득 찼습니다!");



        }

        // U - 아이템 사용

        if (Input.GetKeyDown(KeyCode.U))
        {

            if (inventory[0] != "비어있음")
            {


                Debug.Log(inventory[0] + "(을)를 사용했습니다!");
                inventory[0] = "비어있음";

            }
        }

        // S - 독사과 버리기

        if (Input.GetKeyDown(KeyCode.S))
        {
        
            for (int i = 0; i < inventory.Length; i++)
            {
            

                if (inventory[i] == "독사과")
                {


                    inventory[i] = "비어있음";
                    Debug.Log((i + 1) + "번 슬롯의 독사과를 모두 버렸습니다!");
                }


            }



        }



    }





}