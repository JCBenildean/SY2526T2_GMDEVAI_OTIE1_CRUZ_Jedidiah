using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnitSelectorManager : MonoBehaviour
{
    public FollowPath selectedTank;
    public Button[] tankButtons;

    public void SelectTank(FollowPath tank)
    {
        selectedTank = tank;

        foreach (Button b in tankButtons)
        {
            ColorBlock cb = b.colors;
            cb.normalColor = Color.white;
            b.colors = cb;
        }

        Button btn = EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
        if (btn != null)
        {
            ColorBlock cb = btn.colors;
            cb.normalColor = cb.pressedColor;
            btn.colors = cb;
        }
    }

    public void CommandGoToHelipad()
    {
        if (selectedTank != null)
            selectedTank.GoToHelipad();
    }

    public void CommandGoToRuins()
    {
        if (selectedTank != null)
            selectedTank.GoToRuins();
    }

    public void CommandGoToFactory()
    {
        if (selectedTank != null)
            selectedTank.GoToFactory();
    }

    public void CommandGoToTwinMountains()
    {
        if (selectedTank != null)
            selectedTank.GoToTwinMountains();
    }

    public void CommandGoToBarracks()
    {
        if (selectedTank != null)
            selectedTank.GoToBarracks();
    }

    public void CommandGoToCommandCenter()
    {
        if (selectedTank != null)
            selectedTank.GoToCommandCenter();
    }

    public void CommandGoToOilRefinery()
    {
        if (selectedTank != null)
            selectedTank.GoToOilRefinery();
    }

    public void CommandGoToTankers()
    {
        if (selectedTank != null)
            selectedTank.GoToTankers();
    }

    public void CommandGoToRadar()
    {
        if (selectedTank != null)
            selectedTank.GoToRadar();
    }

    public void CommandGoToCommandPost()
    {
        if (selectedTank != null)
            selectedTank.GoToCommandPost();
    }

    public void CommandGoToMiddle()
    {
        if (selectedTank != null)
            selectedTank.GoToMiddle();
    }

}
