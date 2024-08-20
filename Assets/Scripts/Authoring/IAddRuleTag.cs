using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IAddRuleTag
{
    public int Radius { get; set; }
    public void AddTag(GameObject tag);
}
