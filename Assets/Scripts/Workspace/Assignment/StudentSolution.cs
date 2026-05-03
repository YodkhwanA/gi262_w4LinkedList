using AssignmentSystem.Services;
using Codice.Client.Common.GameUI;
using Codice.CM.Client.Differences;
using Codice.CM.Common.Selectors;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Windows;
using static Codice.CM.Common.CmCallContext;
using static PlasticPipe.PlasticProtocol.Messages.Serialization.ItemHandlerMessagesSerialization;
using Debug = AssignmentSystem.Services.AssignmentDebugConsole;

namespace Assignment
{
    public class StudentSolution : MonoBehaviour, IAssignment
    {
        #region Lecture

        public void LCT01_SyntaxLinkedList()
        {
            LinkedList<string> linkedlist = new LinkedList<string>();
            linkedlist.AddLast("Node 1"); // ["Node 1"]
            linkedlist.AddLast("Node 2"); // ["Node 1"]->["Node 2"]

            linkedlist.AddFirst("Node 0"); // ["Node 0"]->["Node 1"]->["Node 2"]

            PrintLCT01(linkedlist);

            LinkedListNode<string> firstNode = linkedlist.First;
            Debug.Log($"first {firstNode.Value}");

            LinkedListNode<string> lastNode = linkedlist.Last;
            Debug.Log($"last {lastNode.Value}");

            //Debug.Log(firstNode.Next.Value);
            //Debug.Log(lastNode.Previous.Value);

            LinkedListNode<string> node1 = linkedlist.Find("Node 1");
            Debug.Log(node1.Previous.Value);
            Debug.Log(node1.Next.Value);

            if (firstNode.Previous == null)
            {
                Debug.Log("firstNode.Previous is null");
            }
            if (lastNode.Next == null)
            {
                Debug.Log("lastNode.Next is null");
            }

            linkedlist.AddAfter(node1, "Node 1.5");
            linkedlist.AddBefore(node1, "Node 0.5");
            PrintLCT01(linkedlist);
            // ["Node 0"]->["Node 0.5"]->["Node 1"]->["Node 1.5"]->["Node 2"]

            linkedlist.RemoveFirst();
            PrintLCT01(linkedlist);
            // ["Node 0.5"]->["Node 1"]->["Node 1.5"]->["Node 2"]

            linkedlist.Remove("Node 2");
            PrintLCT01(linkedlist);
            // ["Node 0.5"]->["Node 1"]->["Node 1.5"]
        }

        private void PrintLCT01(LinkedList<string> linkedlist)
        {
            Debug.Log("LinkedList ...");
            foreach (var node in linkedlist)
            {
                Debug.Log(node);
            }
        }

        public void LCT02_SyntaxHashTable()
        {
            // 1. สร้าง Hashtable
            Hashtable hashtable = new Hashtable();

            // 2. การเพิ่มข้อมูลลงใน Hashtable
            hashtable.Add(1, "Apple");
            hashtable.Add(2, "Banana");
            hashtable.Add("bad-fruit", "Rotten Tomato");

            // 3. เข้าถึงข้อมูลใน Hashtable ด้วย Key
            string fruit1 = (string)hashtable[1];
            string fruit2 = (string)hashtable[2];
            string badFruit = (string)hashtable["bad-fruit"];
            Debug.Log($"fruit1: {fruit1}");
            Debug.Log($"fruit2: {fruit2}");
            Debug.Log($"badFruit: {badFruit}");

            // 4. แสดงข้อมูลใน Hashtable
            LCT02_PrintHashTable(hashtable);

            // 5. ตรวจสอบการมีอยู่ของ Key
            int key = 2;
            if (hashtable.ContainsKey(key))
            {
                Debug.Log($"found {key}");
            }
            else
            {
                Debug.Log($"not found {key}");
            }

            // 6. ลบข้อมูลออกจาก Hashtable
            int keyToRemove = 1;
            hashtable.Remove(keyToRemove);
            LCT02_PrintHashTable(hashtable);
        }

        private void LCT02_PrintHashTable(Hashtable hashtable)
        {
            // 4. แสดงข้อมูลใน Hashtable
            Debug.Log("table ...");
            foreach (DictionaryEntry entry in hashtable)
            {
                Debug.Log($"Key: {entry.Key}, Value: {entry.Value}");
            }
        }

        public void LCT03_SyntaxDictionary()
        {

            // 1. สร้าง Dictionary โดยระบุชนิดของ Key และ Value
            // กำหนดให้ Key เป็น int และ Value เป็น string
            Dictionary<int, string> dictionary = new Dictionary<int, string>();

            // 2. การเพิ่มข้อมูลลงใน Dictionary
            dictionary.Add(1, "Apple");
            dictionary.Add(2, "Banana");
            dictionary[3] = "Cherry";

            // 3. แสดงข้อมูลใน Dictionary
            LCT03_PrintDictionary(dictionary);

            // 4. การตรวจสอบการมีอยู่ของคีย์ และการดึงค่าออกมาโดยใช้
            int keyToCheck = 1;
            bool hasKey = dictionary.ContainsKey(keyToCheck);
            Debug.Log($"has key {keyToCheck} : {hasKey}");
            if (hasKey)
            {
                string value = dictionary[keyToCheck];
                Debug.Log($"value of key {keyToCheck} : {value}");
            }

            // 5. การดึง key ออกมาทั้งหมด
            Debug.Log("All keys in dictionary:");
            foreach (int key in dictionary.Keys)
            {
                Debug.Log(key);
            }

            // 6. ลบข้อมูลออกจาก Dictionary
            int keyToRemove = 1;
            dictionary.Remove(keyToRemove);
            LCT03_PrintDictionary(dictionary);

            // 7. clear ข้อมูลใน Dictionary
            dictionary.Clear();
        }

        private void LCT03_PrintDictionary(Dictionary<int, string> dictionary)
        {
            // 3. แสดงข้อมูลใน Dictionary
            Debug.Log($"Dictionary has {dictionary.Count} keys");
            foreach (KeyValuePair<int, string> entry in dictionary)
            {
                Debug.Log($"Key: {entry.Key}, Value: {entry.Value}");
            }
        }


        #endregion

        #region Assignment

        public void AS01_CountWords(string[] words)
        {
            
            // ประกาศ Dictionary เพื่อเก็บ คำ -> จำนวน
            Dictionary<string, int> dict = new Dictionary<string, int>();

            // loop ผ่านทุกคำใน array
            foreach (string word in words)
            {
                if (dict.ContainsKey(word))
                {
                    // ถ้ามีอยู่แล้ว ให้ +1
                    dict[word]++;
                }
                else
                {
                    // ถ้าไม่มี ให้เพิ่มใหม่เริ่มที่ 1
                    dict[word] = 1;
                }
            }
            
            AS01_CountWords(dict);
        }
        private void AS01_CountWords(Dictionary<string, int> dict)
        {
            foreach (var kv in dict)
            {
                Debug.Log($"word: '{kv.Key}' count: {kv.Value}");
            }
        }

        public void AS02_CountNumber(int[] numbers)
        {
            Dictionary<int, int> count = new Dictionary<int, int>();

            foreach(int number in numbers)
            {
                if (count.ContainsKey(number))
                {
                    count[number]++;
                }
                else
                {
                    count[number] = 1;
                }
            }

            AS02_CountNumber(count);
 
        }
        private void AS02_CountNumber(Dictionary<int, int> count)
        {
            foreach (var kv in count)
            {
                Debug.Log($"number: {kv.Key} count: {kv.Value}");
            }
        }

        public void AS03_CheckValidBrackets(string input)
        {
            //สร้าง dict เพื่อสร้าง map หรือตาราง
            Dictionary<char, char> check = new Dictionary<char, char>()
            {
                { ')', '(' },
                { ']', '[' },
                { '}', '{' }
            };

            //linkedlist ไว้ตามวงเล็บ
            LinkedList<char> stack = new LinkedList<char>();

            foreach (char c in input)
            {
                if (check.ContainsValue(c))
                {
                    stack.AddLast(c);
                    
                }
                else if (check.ContainsKey(c)) //ถ้าวงเล็บปิดไม่มีให้พิมพ์ว่าผิดพลาด (Invalid)
                {
                    if (stack.Count == 0 || stack.Last.Value != check[c])
                    {
                        Debug.Log("Invalid");
                        return;
                    }

                    stack.RemoveLast();
                }
            }

            Debug.Log(stack.Count == 0 ? "Valid" : "Invalid");
        }


        public void AS04_PrintReverseLinkedList(LinkedList<int> list)
        {
            //ตรวจสอบว่า list เป็น null หรือมีจำนวน 0 elements
            if (list == null || list.Count == 0)
            {
                Debug.Log("List is empty");
                return;
            }

            //เรียกใช้ linklist ตัวเก่า
            var current = list.Last;
            
            //while loop เริ่มจากตัวท้ายสุดวนไป Previous
            while (current != null)
            {
                Debug.Log(current.Value);
                current = current.Previous;
            }
        }

        public void AS05_FindMiddleElement(LinkedList<string> list)
        {
            if (list == null || list.Count == 0)
            {
                Debug.Log("List is empty");
                return;
            }
            //เป็นการกำหนดก้าวแรกที่เริ่มเดินเพื่อให้เขียนก้าว 1 or 2 ต่อได้
            var slow = list.First;
            var fast = list.First;
            while (fast != null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;
            }
            Debug.Log(slow.Value);
        }

        public void AS06_MergeDictionaries(Dictionary<string, int> dict1, Dictionary<string, int> dict2)
        {
            //สร้าง dict ใหม่โดยสร้างทับ dict1
            Dictionary<string, int> merged = new Dictionary<string, int>(dict1);

            //วนลูปผ่าน dict2
            foreach (var kvp in dict2)
            {
                if (merged.ContainsKey(kvp.Key))
                {
                    // ถ้ามี key อยู่แล้วให้บวกค่า
                    merged[kvp.Key] += kvp.Value;
                }
                else
                {
                    merged[kvp.Key] = kvp.Value;
                }
            }

            foreach (var kvp in merged)
            {
                Debug.Log($"key: {kvp.Key}, value: {kvp.Value}");
            }
        }

        public void AS07_RemoveDuplicatesFromLinkedList(LinkedList<int> list)
        {
            if (list == null || list.Count <= 1)
            {
                return;
            }

            Dictionary<int, bool> count = new Dictionary<int, bool>();
            var current = list.First;

            while (current != null)
            {
                if (count.ContainsKey(current.Value))
                {
                    //เก็บ node ถัดไปก่อนลบ
                    var next = current.Next;
                    list.Remove(current);
                    current = next;
                }
                else
                {
                    count[current.Value] = true; //เก็บว่าค่านี้เจอแล้ว
                    current = current.Next;
                }
            }

            foreach (var val in list)
            {
                Debug.Log (val);
            }

        }

        public void AS08_TopFrequentNumber(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
            {
                Debug.Log("Input array is empty");
                return;
            }

            Dictionary <int, int> count = new Dictionary<int, int>();

            //หาความถี่เกี่ยวกับเลข
            foreach (var num in numbers)
            {
                if (count.ContainsKey(num))
                {
                    count[num]++;
                }
                else
                {
                    count[num] = 1;
                }
            }

            //หาเลขที่มีความถี่สูงที่สุด
            int topNumber = 0;
            int maxCount = 0;

            foreach (var kvp in count)
            {
                if (kvp.Value > maxCount)
                {
                    topNumber = kvp.Key;
                    maxCount = kvp.Value;
                }
            }

            Debug.Log($"{topNumber} count: {maxCount}");
        }

        public void AS09_PlayerInventory(Dictionary<string, int> inventory, string itemName, int quantity)
        {
            if (inventory == null || inventory.Count == 0)
            {
                Debug.Log("Inventory is null");
                return;
            }

            //เช็คว่า itemName มีจำนวนอยู่แล้วให้เพิ่มจำนวน ถ้าไม่มีให้เพิ่มไอเท็ม
            if (inventory.ContainsKey(itemName))
            {
                inventory[itemName] += quantity;
            }
            else
            {
                inventory[itemName] = quantity;
            }

            //แสดงผล
            List<string> items = new List<string>();
            foreach (var kvp in inventory)
            {
                items.Add($"{kvp.Key}: {kvp.Value}");
            }
            Debug.Log(string.Join(",",items));
        }

        #endregion 

        #region Extra

        public void EX01_GameEventQueue(LinkedList<GameEvent> eventQueue)
        {
            if (eventQueue == null || eventQueue.Count == 0)
            {
                Debug.Log("Event queue is empty");
                return;
            }
            
            //วนลูปประมวลผลทุก event ใน queue
            while (eventQueue.Count > 0)
            {
                var currentEvent = eventQueue.First.Value; //ประกาศว่าสร้าง node จากอะไรลำดับไหน
                eventQueue.RemoveFirst(); //โดยดึงออกจากต้น (RemoveFirst)
                
                Debug.Log($"Processing event: {currentEvent.Name}");
                Debug.Log($"Remaining events in queue: {eventQueue.Count}");
                //Debug.Log(currentEvent.EventType);


                switch (currentEvent.EventType)
                {
                    case "enemy":
                        Debug.Log($"Enemy event processed - {currentEvent.Name}");
                        break;
                    case "powerup":
                        Debug.Log($"Power-up event processed - {currentEvent.Name}");
                        break;
                    case "level":
                        Debug.Log($"Level event processed - {currentEvent.Name}");
                        break;
                    case "achievement":
                        Debug.Log($"Achievement unlocked - First kill");
                        break;

                    default:
                        Debug.Log("Generic event processed - Mystery event");
                        break;

                }

                //Debug.Log($"Remaining events in queue: {eventQueue.Count}");
            }

            var events = new LinkedList<GameEvent>();
            events.AddLast(new GameEvent("enemy", "Goblin appeared"));
            events.AddLast(new GameEvent("powerup", "Health boost found"));
            events.AddLast(new GameEvent("level", "Reached level 2"));

            //Debug.Log(events);
            //EX01_GameEventQueue(events);

        }

        public void EX02_PlayerStatsTracker(Dictionary<string, int> playerStats, string statName, int value)
        {
            // check null
            if (playerStats == null)
            {
                Debug.Log("Player stats is null");
                return;
            }

            //เพิ่มค่า stat
            if (playerStats.ContainsKey(statName))
            {
                playerStats[statName] += value;
            }
            else
            {
                playerStats[statName] = value;
            }

            Debug.Log($"Updated {statName}: {playerStats[statName]}"); //เลือกเขียนอัพเดตด้านหลังเป็น statName ไม่ใช่ value
            
            Debug.Log("Current player statistics:");
            foreach (var stat in playerStats)
            {
                Debug.Log($"{stat.Key}: {stat.Value}");
            }

        }

        #endregion
    }
}