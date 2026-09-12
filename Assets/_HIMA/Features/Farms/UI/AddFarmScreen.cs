using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AddFarmScreen : MonoBehaviour
{
    [Header("Basic Info")]
    [SerializeField] private TMP_InputField farmNameInput;
    [SerializeField] private TMP_InputField descriptionInput;

    [Header("Location")]
    [SerializeField] private TMP_InputField countryInput;
    [SerializeField] private TMP_InputField cityInput;
    [SerializeField] private TMP_InputField addressInput;

    [Header("Area")]
    [SerializeField] private TMP_InputField areaInput;
    [SerializeField] private TMP_Dropdown areaUnitDropdown;

    [Header("UI")]
    [SerializeField] private Button createButton;
    [SerializeField] private TMP_Text errorText;

    public UnityEvent<string> OnFarmCreated;


    private void Awake()
    {
        SetupAreaUnitDropdown();

        createButton.onClick.AddListener(CreateFarm);
    }


    private void SetupAreaUnitDropdown()
    {
        areaUnitDropdown.ClearOptions();

        areaUnitDropdown.AddOptions(
            new List<string>()
            {
                "فدان",
                "هكتار",
                "متر مربع",
                "Acre"
            });

        areaUnitDropdown.value = 0;
        areaUnitDropdown.RefreshShownValue();
    }


    private async void CreateFarm()
    {
        errorText.text = "";


        // =========================================================
        // Validation
        // =========================================================

        if (string.IsNullOrWhiteSpace(farmNameInput.text))
        {
            errorText.text = "من فضلك أدخل اسم المزرعة.";
            return;
        }


        if (string.IsNullOrWhiteSpace(countryInput.text))
        {
            errorText.text = "من فضلك أدخل الدولة.";
            return;
        }


        if (string.IsNullOrWhiteSpace(cityInput.text))
        {
            errorText.text = "من فضلك أدخل المدينة.";
            return;
        }


        if (!double.TryParse(areaInput.text, out double area))
        {
            errorText.text = "من فضلك أدخل مساحة صحيحة.";
            return;
        }


        // =========================================================
        // Create Farm
        // =========================================================

        try
        {
            createButton.interactable = false;


            CreateFarmRequest request =
                new CreateFarmRequest
                {
                    // مؤقتاً لحد ما نضيف Authentication
                    OrganizationId = "ORG_TEST",

                    Name = farmNameInput.text.Trim(),

                    Description =
                        descriptionInput.text.Trim(),

                    Country =
                        countryInput.text.Trim(),

                    City =
                        cityInput.text.Trim(),

                    Address =
                        addressInput.text.Trim(),

                    Area = area,

                    AreaUnit =
                        (AreaUnit)areaUnitDropdown.value
                };


            Farm farm =
                await HimaAppContext.Instance
                    .FarmService
                    .CreateFarmAsync(request);


            Debug.Log(
                $"Farm Created: {farm.Name} - {farm.Id}"
            );


            Debug.Log(
                $"Location: {farm.Location.Country} - {farm.Location.City}"
            );


            OnFarmCreated?.Invoke(farm.Id);
        }
        catch (Exception exception)
        {
            errorText.text =
                exception.Message;

            Debug.LogException(exception);
        }
        finally
        {
            createButton.interactable = true;
        }
    }


    private void OnDestroy()
    {
        createButton.onClick.RemoveListener(CreateFarm);
    }
}