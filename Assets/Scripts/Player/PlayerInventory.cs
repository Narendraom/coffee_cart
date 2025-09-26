// PlayerInventory.cs
using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    public int maxBeanCapacity = 3;
    public int maxCoffeeCapacity = 3;
    public Transform stackPosition;
    public float stackOffset = 0.5f;

    private List<GameObject> beanStack = new List<GameObject>();
    private List<GameObject> coffeeStack = new List<GameObject>();

    public int BeanCount => beanStack.Count;
    public int CoffeeCount => coffeeStack.Count;
    public bool CanCarryMoreBeans => beanStack.Count < maxBeanCapacity;
    public bool CanCarryMoreCoffee => coffeeStack.Count < maxCoffeeCapacity;
    public bool HasBeans => beanStack.Count > 0;
    public bool HasCoffee => coffeeStack.Count > 0;

    void Start()
    {
        if (stackPosition == null)
            stackPosition = transform;
    }

    public bool AddBean(GameObject beanPrefab)
    {
        if (!CanCarryMoreBeans) return false;

        GameObject newBean = Instantiate(beanPrefab, GetStackPosition(beanStack.Count), Quaternion.identity);
        newBean.transform.SetParent(transform);
        newBean.GetComponent<Collider>().enabled = false;
        beanStack.Add(newBean);

        return true;
    }

    public bool RemoveBean()
    {
        if (!HasBeans) return false;

        GameObject beanToRemove = beanStack[beanStack.Count - 1];
        beanStack.RemoveAt(beanStack.Count - 1);
        Destroy(beanToRemove);

        return true;
    }

    public bool AddCoffee(GameObject coffeePrefab)
    {
        if (!CanCarryMoreCoffee) return false;

        GameObject newCoffee = Instantiate(coffeePrefab, GetStackPosition(coffeeStack.Count), Quaternion.identity);
        newCoffee.transform.SetParent(transform);
        newCoffee.GetComponent<Collider>().enabled = false;
        coffeeStack.Add(newCoffee);

        return true;
    }

    public bool RemoveCoffee()
    {
        if (!HasCoffee) return false;

        GameObject coffeeToRemove = coffeeStack[coffeeStack.Count - 1];
        coffeeStack.RemoveAt(coffeeStack.Count - 1);
        Destroy(coffeeToRemove);

        return true;
    }

    Vector3 GetStackPosition(int stackIndex)
    {
        return stackPosition.position + Vector3.up * (stackIndex * stackOffset + 1f);
    }
}