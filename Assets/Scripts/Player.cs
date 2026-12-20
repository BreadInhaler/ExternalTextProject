using NUnit.Framework.Constraints;
using UnityEngine;

public class Player : Character{
    public Wallet wallet;
    public Inventory inventory = new Inventory();
    public void Start(){
        wallet = new Wallet(this,10000);
    }
}