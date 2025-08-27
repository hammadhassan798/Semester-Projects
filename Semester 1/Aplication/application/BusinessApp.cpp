#include <iostream>
#include <string>
#include <cstdlib>
 // For system("cls") or system("clear")
using namespace std;

// Data storage for flights and bookings
const int MAX_FLIGHTS = 10;
const int MAX_BOOKINGS = 10;

string flights[MAX_FLIGHTS] = {"Flight1 - 10:00 AM", "Flight2 - 2:00 PM", "Flight3 - 6:00 PM"};
int totalFlights = 3;

string myBookings[MAX_BOOKINGS]; // Bookings for the logged-in passenger
int totalBookings = 0;

// Predefined login credentials
string adminUsername[100];
string adminPassword[100];
string passengerUsername[100];
string passengerPassword[100];

int loginCount=0,loginCount1=0;
int option;

// Function prototypes
void clearScreen();
void pauseScreen();
void signUp();
int login();
void manageFlights();
void viewAvailableFlights();
void bookFlight();
void viewMyFlights();
void updateMyFlights();
void deleteMyFlights();
void passengerManagement();
void manageAirplanes();
void printLogo();





// Main function
int main() {
    while(true)
    {
        clearScreen();
        printLogo();
        cout << "\n=== AIRLINE MANAGEMENT SYSTEM ===\n";
        cout << "1. Sign Up\n2. Sign In\n3. Exit\n";
        cin >> option;
        if(option == 1)
        {
            signUp();
        }
        else if(option == 2)
        {
            int role = login(); // Perform login
        if (role == 1) {
            while (true) {
                clearScreen();
                cout << "\n=== ADMIN MENU ===\n";
                cout << "1. Manage Flights\n2. Manage Airplanes\n3. Manage Passengers\n4. Logout\n";
                cout << "Select an option: ";
                int adminChoice;
                cin >> adminChoice;

                if (adminChoice == 1) manageFlights();
                else if (adminChoice == 2) manageAirplanes();
                else if (adminChoice == 3) passengerManagement();
                else if (adminChoice == 4) break; // Logout
                else cout << "Invalid option! Try again.\n";
            }
        } else if (role == 2) {
            while (true) {
                clearScreen();
                cout << "\n=== PASSENGER MENU ===\n";
                cout << "1. View Available Flights\n2. Book a Flight\n3. View My Flights\n4. Update My Flights\n5. Delete My Flights\n6. Logout\n";
                cout << "Select an option: ";
                int passengerChoice;
                cin >> passengerChoice;

                if (passengerChoice == 1) viewAvailableFlights();
                else if (passengerChoice == 2) bookFlight();
                else if (passengerChoice == 3) viewMyFlights();
                else if (passengerChoice == 4) updateMyFlights();
                else if (passengerChoice == 5) deleteMyFlights();
                else if (passengerChoice == 6) break; // Logout
                else cout << "Invalid option! Try again.\n";
            }
        } else {
            cout << "Invalid login credentials. Try again later.\n";
            pauseScreen();
        }
        }
        else if(option == 3)
        {
            cout << "Exiting the system. Allah Hafiz!\n";
            break;
        }
        else{
            cout << "Invalid Option";
            pauseScreen();
        }
    }
    return 0;
}



// Function to clear the screen
void clearScreen() {
#ifdef _WIN32
    system("cls"); // Windows
#else
    system("clear"); // Linux/MacOS
#endif
}

// Function to pause execution until the user presses Enter
void pauseScreen() {
    cout << "\nPress Enter to continue...";
    cin.ignore();
    cin.get();
}

void signUp()
{
    clearScreen();
    cout << "=== Airline Management System SignUp ===\n";
    string option3;
    string type;
    string admin;
    string name,password;
    cout << "Enter User Name: ";
    cin.ignore();
    getline(cin, name);
    cout << "Enter Password: ";
    cin >> password;
    cout << endl;
    cout << "Enter Your Type : ";
    cin >> type;
    if(type == "admin")
    {
        adminUsername[loginCount] = name;
        adminPassword[loginCount] = password;
        loginCount++;
    }
    else if(type == "passenger")
    {
        passengerUsername[loginCount1] = name;
        passengerPassword[loginCount1] = password;
        loginCount1++;
    }
    if (!(type != "admin" && type != "passenger"))
    {
        cout << "Sign-up successful! You can now log in.\n";
        pauseScreen();
        return;
    }
    else
    {
        cout << "Invalid role! Role must be 'admin' or 'customer'. Sign-up failed.\n";
        pauseScreen();
        return;
    }
}

// Login function
int login() {

    clearScreen();
    cout << "=== Airline Management System Login ===\n";
    string username, password,type;
    cout << "Enter Username: ";
    cin.ignore();
    getline(cin, username);
    cout << "Enter Password: ";
    cin >> password;
    cout << endl;
    cout << "Enter Your Type: ";
    cin >> type;
    if(type == "admin")
    {
    for (int i = 0; i < loginCount; i++)
    {
        if (username == adminUsername[i] && password == adminPassword[i]) {
            cout << "Login successful!\n";
            pauseScreen();
            return 1; // Admin
        }
    }
    }
    if(type == "passenger")
    {
    for (int i = 0; i < loginCount1; i++)
    {
        if (username == passengerUsername[i] && password == passengerPassword[i]) {
            cout << "Login successful!\n";
            pauseScreen();
            return 2; // Passenger
        }
    }
    }
}    


// Admin: Manage Flights
void manageFlights() {
    while (true) {
        clearScreen();
        cout << "=== Manage Flights ===\n";
        for (int i = 0; i < totalFlights; i++) {
            cout << i + 1 << ". " << flights[i] << endl;
        }
        cout << "\n1. Add a Flight\n2. Remove a Flight\n3. Update a Flight\n4. Exit to Main Menu\n";
        int choice;
        cout << "Select an option: ";
        cin >> choice;

        if (choice == 1) {
            clearScreen();
            if (totalFlights < MAX_FLIGHTS) {
                cout << "Enter new flight details (e.g., Flight4 - 8:00 PM): ";
                cin.ignore();
                getline(cin, flights[totalFlights]);
                totalFlights++;
                cout << "Flight added successfully!\n";
            } else {
                cout << "Cannot add more flights. Flight list is full.\n";
            }
        } else if (choice == 2) {
            clearScreen();
            int flightNum;
            cout << "Enter the flight number to remove: ";
            cin >> flightNum;
            if (flightNum > 0 && flightNum <= totalFlights) {
                for (int i = flightNum - 1; i < totalFlights - 1; i++) {
                    flights[i] = flights[i + 1];
                }
                totalFlights--;
                cout << "Flight removed successfully!\n";
            } else {
                cout << "Invalid flight number.\n";
            }
        } 
        else if (choice == 3) { 
            clearScreen();
            // Update a flight
            if (totalFlights == 0) {
                cout << "No airplanes to update.\n";
            } else {
                int flightNum;
                cout << "Enter the airplane number to update: ";
                cin >> flightNum;
                if (flightNum > 0 && flightNum <= totalFlights) {
                    cout << "Current details: " << flights[flightNum - 1] << "\n";
                    cout << "Enter new Flight details: ";
                    cin.ignore();
                    getline(cin, flights[flightNum - 1]);
                    cout << "Flight updated successfully!\n";
                } else {
                    cout << "Invalid Flight number.\n";
                }
            }
        } 
        else if (choice == 4) {
            break; // Exit the loop and return to the admin menu
        } else {
            cout << "Invalid option! Try again.\n";
        }
        pauseScreen();
    }
}

// Passenger: View Available Flights
void viewAvailableFlights() {
    while (true) {
        clearScreen();
        cout << "=== Available Flights ===\n";
        for (int i = 0; i < totalFlights; i++) {
            cout << i + 1 << ". " << flights[i] << endl;
        }
        cout << "\n1. Refresh List\n2. Exit to Main Menu\n";
        int choice;
        cout << "Select an option: ";
        cin >> choice;

        if (choice == 1) {
            continue; // Refresh the menu
        } else if (choice == 2) {
            break; // Exit the loop and return to the passenger menu
        } else {
            cout << "Invalid option! Try again.\n";
        }
        pauseScreen();
    }
}

// Passenger: Book a Flight
void bookFlight() {
    clearScreen();
    cout << "=== Book a Flight ===\n";
    for (int i = 0; i < totalFlights; i++) {
        cout << i + 1 << ". " << flights[i] << endl;
    }
    int choice;
    cout << "Select a flight to book (1-" << totalFlights << "): ";
    cin >> choice;

    if (choice > 0 && choice <= totalFlights && totalBookings < MAX_BOOKINGS) {
        myBookings[totalBookings] = flights[choice - 1];
        totalBookings++;
        cout << "Flight booked successfully!\n";
    } else if (totalBookings >= MAX_BOOKINGS) {
        cout << "Cannot book more flights. Booking list is full.\n";
    } else {
        cout << "Invalid choice.\n";
    }
    pauseScreen();
}

// Passenger: View My Flights
void viewMyFlights() {
    while (true) {
        clearScreen();
        cout << "=== My Flights ===\n";
        if (totalBookings == 0) {
            cout << "You have no bookings yet.\n";
        } else {
            for (int i = 0; i < totalBookings; i++) {
                cout << i + 1 << ". " << myBookings[i] << endl;
            }
        }
        cout << "\n1. Refresh List\n2. Exit to Main Menu\n";
        int choice;
        cout << "Select an option: ";
        cin >> choice;

        if (choice == 1) {
            continue; // Refresh the menu
        } 
        else if (choice == 2) {
            break; // Exit the loop and return to the passenger menu
        } else {
            cout << "Invalid option! Try again.\n";
        }
        pauseScreen();
    }
}

void updateMyFlights()
{
    // Update a flight
    if (totalFlights == 0) {
        cout << "No airplanes to update.\n";
    } else {
        int flightNum;
        cout << "Enter the airplane number to update: ";
        cin >> flightNum;
        if (flightNum > 0 && flightNum <= totalFlights) {
            cout << "Current details: " << flights[flightNum - 1] << "\n";
            cout << "Enter new Flight details: ";
            cin.ignore();
            getline(cin, flights[flightNum - 1]);
            cout << "Flight updated successfully!\n";
        } else {
            cout << "Invalid Flight number.\n";
        }
    }
} 

void deleteMyFlights()
{
    int flightNum;
    cout << "Enter the flight number to remove: ";
    cin >> flightNum;
    if (flightNum > 0 && flightNum <= totalFlights) {
        for (int i = flightNum - 1; i < totalFlights - 1; i++) {
            flights[i] = flights[i + 1];
        }
        totalFlights--;
        cout << "Flight removed successfully!\n";
    } else {
        cout << "Invalid flight number.\n";
    }
}


// Constants for maximum storage
const int MAX_PASSENGERS = 100; // Maximum number of passengers
const int MAX_AIRPLANES = 50;  // Maximum number of airplanes

// Arrays to store passenger names and airplane details
string passengers[MAX_PASSENGERS]; // Array to store passenger names
string airplanes[MAX_AIRPLANES];   // Array to store airplane details

// Current counts of passengers and airplanes
int totalPassengers = 0; // Number of passengers currently in the system
int totalAirplanes = 0;  // Number of airplanes currently in the system

// Temporary variables for user inputs
int choice;              // Stores the user's menu choice
int passengerNum;        // Stores the index of a passenger for removal
int airplaneNum;         // Stores the index of an airplane for removal
string input;            // Temporary variable for user input


void passengerManagement() {
    while (true) {
        clearScreen();
        cout << "=== Passenger Management ===\n";
        for (int i = 0; i < totalPassengers; i++) {
            cout << i + 1 << ". " << passengers[i] << endl;
        }
        cout << "\n1. Add a Passenger\n2. Remove a Passenger\n3. Update a Passenger\n4. Exit to Main Menu\n";
        int choice;
        cout << "Select an option: ";
        cin >> choice;

        if (choice == 1) {
            clearScreen();
            if (totalPassengers < MAX_PASSENGERS) {
                cout << "Enter new passenger name: ";
                cin.ignore();
                getline(cin, passengers[totalPassengers]);
                totalPassengers++;
                cout << "Passenger added successfully!\n";
            } else {
                cout << "Cannot add more passengers. Passenger list is full.\n";
            }
        } else if (choice == 2) {
            clearScreen();
            int passengerNum;
            cout << "Enter the passenger number to remove: ";
            cin >> passengerNum;
            if (passengerNum > 0 && passengerNum <= totalPassengers) {
                for (int i = passengerNum - 1; i < totalPassengers - 1; i++) {
                    passengers[i] = passengers[i + 1];
                }
                totalPassengers--;
                cout << "Passenger removed successfully!\n";
            } else {
                cout << "Invalid passenger number.\n";
            }
        } 
        else if (choice == 3) { 
            clearScreen();
            // Update a passenger
            if (totalPassengers == 0) {
                cout << "No Passengers to update.\n";
            } else {
                int passengerNum;
                cout << "Enter the Passenger number to update: ";
                cin >> passengerNum;
                if (passengerNum > 0 && passengerNum <= totalPassengers) {
                    cout << "Current details: " << passengers[passengerNum - 1] << "\n";
                    cout << "Enter new Passenger details: ";
                    cin.ignore();
                    getline(cin, passengers[passengerNum - 1]);
                    cout << "Passenger updated successfully!\n";
                } else {
                    cout << "Invalid Passenger number.\n";
                }
            }
        } 
        else if (choice == 4) {
            break; // Exit the loop and return to the admin menu
        } else {
            cout << "Invalid option! Try again.\n";
        }
        pauseScreen();
    }
}

void manageAirplanes() {
    while (true) {
        clearScreen();
        cout << "=== Manage Airplanes ===\n";

        if (totalAirplanes == 0) {
            cout << "No airplanes available.\n";
        } else {
            for (int i = 0; i < totalAirplanes; i++) {
                cout << i + 1 << ". " << airplanes[i] << endl;
            }
        }

        cout << "\n1. Add an Airplane";
        cout << "\n2. Remove an Airplane";
        cout << "\n3. Update an Airplane";
        cout << "\n4. Delete All Airplanes";
        cout << "\n5. Exit to Main Menu\n";

        int choice;
        cout << "Select an option: ";
        cin >> choice;

        if (choice == 1) { 
            clearScreen();
            // Add an airplane
            if (totalAirplanes < MAX_AIRPLANES) {
                cout << "Enter new airplane details (e.g., Boeing 747): ";
                cin.ignore();
                getline(cin, airplanes[totalAirplanes]);
                totalAirplanes++;
                cout << "Airplane added successfully!\n";
            } else {
                cout << "Cannot add more airplanes. The list is full.\n";
            }
        } 
        else if (choice == 2) { 
            clearScreen();
            // Remove an airplane (Alternative Implementation)
            if (totalAirplanes == 0) {
                cout << "No airplanes to remove.\n";
            } else {
                int airplaneNum;
                cout << "Enter the airplane number to remove (1-" << totalAirplanes << "): ";
                cin >> airplaneNum;

                if (airplaneNum >= 1 && airplaneNum <= totalAirplanes) {
                    for (int i = airplaneNum - 1; i < totalAirplanes - 1; i++) {
                        airplanes[i] = airplanes[i + 1];
                    }
                    airplanes[totalAirplanes - 1] = ""; // Optional clear
                    totalAirplanes--;
                    cout << "Airplane removed successfully!\n";
                } else {
                    cout << "Invalid airplane number. Please try again.\n";
                }
            }
        } 
        else if (choice == 3) { 
            clearScreen();
            // Update an airplane
            if (totalAirplanes == 0) {
                cout << "No airplanes to update.\n";
            } else {
                int airplaneNum;
                cout << "Enter the airplane number to update: ";
                cin >> airplaneNum;
                if (airplaneNum > 0 && airplaneNum <= totalAirplanes) {
                    cout << "Current details: " << airplanes[airplaneNum - 1] << "\n";
                    cout << "Enter new airplane details: ";
                    cin.ignore();
                    getline(cin, airplanes[airplaneNum - 1]);
                    cout << "Airplane updated successfully!\n";
                } else {
                    cout << "Invalid airplane number.\n";
                }
            }
        } 
        else if (choice == 4) { 
            clearScreen();
            // Delete all airplanes
            string confirm;
            cout << "Are you sure you want to delete all airplanes? (yes/no): ";
            cin >> confirm;
            if (confirm == "yes" || confirm == "Yes") {
                totalAirplanes = 0;
                cout << "All airplanes deleted successfully!\n";
            } else {
                cout << "Operation cancelled.\n";
            }
        } 
        else if (choice == 5) { 
            // Exit to main menu
            break;
        } 
        else { 
            cout << "Invalid option! Try again.\n";
        }
        pauseScreen();
    }
}

void printLogo()
{
    cout <<"__        __   _                            _____     "<<endl;
    cout <<"\\ \\      / /__| | ___ ___  _ __ ___   ___  |_   _|__  "<<endl;
    cout <<" \\ \\ /\\ / / _ \\ |/ __/ _ \\| '_ ` _ \\ / _ \\   | |/ _ \\ "<<endl;
    cout <<"  \\ V  V /  __/ | (_| (_) | | | | | |  __/   | | (_) |"<<endl;
    cout <<"   \\_/\\_/ \\___|_|\\___\\___/|_| |_| |_|\\___|   |_|\\___/ "<<endl<<endl;
    cout <<" oooooooooooo       .o.        .oooooo..o ooooooooooooo               "<<endl;
    cout <<" `888'     `8      .888.      d8P'    `Y8 8'   888   `8               "<<endl;
    cout <<"  888             .8\"888.     Y88bo.           888                    "<<endl;
    cout <<"  888oooo8       .8' `888.     `\"Y8888o.       888                    "<<endl;
    cout <<"  888    \"      .88ooo8888.        `\"Y88b      888                    "<<endl;
    cout <<"  888          .8'     `888.  oo     .d8P      888                    "<<endl;
    cout <<" o888o        o88o     o8888o 8\"\"88888P'      o888o                   "<<endl;
    cout <<"                                                                      "<<endl;
    cout <<"                                                                      "<<endl;
    cout <<"                                                                      "<<endl;
    cout <<" ooooooooooooo ooooooooo.         .o.         .oooooo.   oooo    oooo "<<endl;
    cout <<" 8'   888   `8 `888   `Y88.      .888.       d8P'  `Y8b  `888   .8P'  "<<endl;
    cout <<"      888       888   .d88'     .8\"888.     888           888  d8'    "<<endl;
    cout <<"      888       888ooo88P'     .8' `888.    888           88888[      "<<endl;
    cout <<"      888       888`88b.      .88ooo8888.   888           888`88b.    "<<endl;
    cout <<"      888       888  `88b.   .8'     `888.  `88b    ooo   888  `88b.  "<<endl;
    cout <<"     o888o     o888o  o888o o88o     o8888o  `Y8bood8P'  o888o  o888o "<<endl;   
}

