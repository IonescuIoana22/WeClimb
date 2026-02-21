using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace WeClimb.Views
{
    public partial class HomePage : ContentPage
    {
        private List<Frame> dayFrames = new List<Frame>();
        private List<Label> dayNameLabels = new List<Label>();
        private List<Label> dayNumberLabels = new List<Label>();
        private DateTime selectedDate;
        private DateTime currentWeekStart;
        private const int DAYS_IN_WEEK = 7;
        private const int VISIBLE_WEEKS = 3; // Number of weeks to load (current, previous, next)

        public HomePage()
        {
            InitializeComponent();
            selectedDate = DateTime.Today;
            currentWeekStart = GetStartOfWeek(selectedDate);
            InitializeCalendar();
            SetupEventHandlers();
        }

        private DateTime GetStartOfWeek(DateTime date)
        {
            // Calculate the start of the week (Sunday)
            return date.AddDays(-(int)date.DayOfWeek);
        }

        private void InitializeCalendar()
        {
            // Clear previous calendar if any
            calendarContainer.Children.Clear();
            dayFrames.Clear();
            dayNameLabels.Clear();
            dayNumberLabels.Clear();
            
            // Update week label
            UpdateWeekLabel();
            
            // Add days for previous, current, and next week
            DateTime startDate = currentWeekStart.AddDays(-DAYS_IN_WEEK); // Previous week
            
            for (int week = 0; week < VISIBLE_WEEKS; week++)
            {
                for (int dayOfWeek = 0; dayOfWeek < DAYS_IN_WEEK; dayOfWeek++)
                {
                    DateTime currentDate = startDate.AddDays(week * DAYS_IN_WEEK + dayOfWeek);
                    AddDayToCalendar(currentDate);
                }
            }
            
            // Select current date
            SelectDate(selectedDate);
            
            // Scroll to current week (middle of the 3 weeks)
            Device.BeginInvokeOnMainThread(() =>
            {
                // Scroll to the middle week (current week)
                int middlePosition = DAYS_IN_WEEK * 3; // Approximate the middle position
                calendarScrollView.ScrollToAsync(middlePosition, 0, false);
            });
        }
        
        private void AddDayToCalendar(DateTime date)
        {
            string[] dayNames = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            int dayOfWeek = (int)date.DayOfWeek;
            
            // Create frame for each day
            Frame dayFrame = new Frame
            {
                CornerRadius = 15,
                Padding = 2,
                BackgroundColor = Colors.White,
                HasShadow = false,
                WidthRequest = 60, // Fixed width for consistent scrolling
                HeightRequest = 70
            };
            
            // Create layout for the day
            StackLayout dayLayout = new StackLayout
            {
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            
            // Create labels for day name and number
            Label dayNameLabel = new Label
            {
                Text = dayNames[dayOfWeek],
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.FromHex("#888888"),
                FontSize = 14
            };
            
            Label dayNumberLabel = new Label
            {
                Text = date.Day.ToString("00"),
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Colors.Black,
                FontSize = 18,
                FontAttributes = FontAttributes.Bold
            };
            
            // Add labels to the layout
            dayLayout.Children.Add(dayNameLabel);
            dayLayout.Children.Add(dayNumberLabel);
            
            // Add layout to the frame
            dayFrame.Content = dayLayout;
            
            // Add tap gesture recognizer to the frame
            TapGestureRecognizer tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (sender, e) => OnDateSelected(sender, e, date);
            dayFrame.GestureRecognizers.Add(tapGesture);
            
            // Add frame to the container
            calendarContainer.Children.Add(dayFrame);
            
            // Store references for later
            dayFrames.Add(dayFrame);
            dayNameLabels.Add(dayNameLabel);
            dayNumberLabels.Add(dayNumberLabel);
        }
        
        private void UpdateWeekLabel()
        {
            // Format: "May 15-21, 2025"
            DateTime weekEnd = currentWeekStart.AddDays(6);
            
            string weekText;
            if (currentWeekStart.Month == weekEnd.Month)
            {
                // Same month
                weekText = $"{currentWeekStart:MMMM} {currentWeekStart.Day}-{weekEnd.Day}, {currentWeekStart.Year}";
            }
            else if (currentWeekStart.Year == weekEnd.Year)
            {
                // Different month, same year
                weekText = $"{currentWeekStart:MMM} {currentWeekStart.Day} - {weekEnd:MMM} {weekEnd.Day}, {currentWeekStart.Year}";
            }
            else
            {
                // Different month and year
                weekText = $"{currentWeekStart:MMM} {currentWeekStart.Day}, {currentWeekStart.Year} - {weekEnd:MMM} {weekEnd.Day}, {weekEnd.Year}";
            }
            
            weekLabel.Text = weekText;
        }
        
        private void SelectDate(DateTime date)
        {
            // Reset all frames
            ResetAllDateFrames();
            
            // Find the frame corresponding to the selected date
            for (int i = 0; i < dayFrames.Count; i++)
            {
                // Calculate the date for this frame
                DateTime frameDate = currentWeekStart.AddDays(-DAYS_IN_WEEK + i);
                
                if (frameDate.Date == date.Date)
                {
                    // Select this frame
                    dayFrames[i].BackgroundColor = Color.FromHex("#468A6F");
                    dayNameLabels[i].TextColor = Colors.White;
                    dayNumberLabels[i].TextColor = Colors.White;
                    
                    // Store the selected date
                    selectedDate = date;
                    
                    // Load data for selected date
                    LoadTrainingDataForSelectedDate();
                    
                    break;
                }
            }
        }

        private void SetupEventHandlers()
        {
            // Event handlers can be set up here
        }

        // Calendar date selection
        private void OnDateSelected(object sender, EventArgs e, DateTime date)
        {
            SelectDate(date);
        }
        
        private void OnPreviousWeekClicked(object sender, EventArgs e)
        {
            // Move to previous week
            currentWeekStart = currentWeekStart.AddDays(-7);
            InitializeCalendar();
        }
        
        private void OnNextWeekClicked(object sender, EventArgs e)
        {
            // Move to next week
            currentWeekStart = currentWeekStart.AddDays(7);
            InitializeCalendar();
        }
        
        private void ResetAllDateFrames()
        {
            // Reset styling for all date frames
            for (int i = 0; i < dayFrames.Count; i++)
            {
                dayFrames[i].BackgroundColor = Colors.White;
                dayNameLabels[i].TextColor = Color.FromHex("#888888");
                dayNumberLabels[i].TextColor = Colors.Black;
            }
        }
        
        private void LoadTrainingDataForSelectedDate()
        {
            // Load the relevant training data for the selected date
            // Implementation would connect to your data source
            
            // For demonstration, you can update UI elements based on the selected date
            // In a real app, this would load actual training data from a database or API
        }

        // Training card navigation
        private void OnGoToClicked(object sender, EventArgs e)
        {
            // Navigate to training details
            // Navigation.PushAsync(new TrainingDetailsPage());
        }
        
        // Track recommendation navigation
        private void OnTrackDetailClicked(object sender, EventArgs e)
        {
            // Navigate to track details
            // Navigation.PushAsync(new TrackDetailsPage());
        }
        
        // Bottom navigation
        private void OnHomeClicked(object sender, EventArgs e)
        {
            // Already on home page
        }
        
        private void OnSearchClicked(object sender, EventArgs e)
        {
            // Navigation.PushAsync(new SearchPage());
        }
        
        private void OnBookmarksClicked(object sender, EventArgs e)
        {
            // Navigation.PushAsync(new BookmarksPage());
        }
        
        private void OnProfileClicked(object sender, EventArgs e)
        {
            // Navigation.PushAsync(new ProfilePage());
        }
        
        private void OnAddButtonClicked(object sender, EventArgs e)
        {
            // Show options for adding new content
            // Could display a popup menu or navigate to creation page
            // Navigation.PushAsync(new NextMovePage());
        }
        private void OnFavoritesClicked(object sender, EventArgs e)
        {
            //Navigation.PushAsync(new FavoritesPage());
        }
    }
}