using Microsoft.Maui.Controls;
using System;

namespace WeClimb;
using WeClimb.Services;


public partial class MainPage : ContentPage
{
    int count = 0;
    private readonly FirebaseService _firebase;

    public MainPage(FirebaseService firebase)
    {
        InitializeComponent();
        _firebase = firebase;
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CounterBtn.Text = $"Clicked {count} time";
        else
            CounterBtn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }
}