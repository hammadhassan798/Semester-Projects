#include <iostream>
#include <string>
#include <windows.h>
using namespace std;

const int MaxVehicles = 10;
const int MaxRoutes = 10;
const int MaxSchedules = 20;
const int MaxBookings = 100;

class Vehicle {
private:
    string iD;
    int capacity;
    string status;
    float fuelLevel;

public:
    Vehicle() {}
    Vehicle(string id, int cap, string stat, float fuel)
        : iD(id), capacity(cap), status(stat), fuelLevel(fuel) {}

    string getId() const { return iD; }
    string getStatus() const { return status; }
    int getCapacity() const { return capacity; }
    float getFuelLevel() const { return fuelLevel; }

    void setStatus(string stat) { status = stat; }
    void setFuelLevel(float fuel) { fuelLevel = fuel; }

    virtual void display() const {
        cout << "Vehicle ID: " << iD
             << ", Capacity: " << capacity
             << ", Status: " << status
             << ", Fuel Level: " << fuelLevel << "%" << endl;
    }

    virtual ~Vehicle() {}
};

class Shuttle : public Vehicle {
public:
    Shuttle() {}
    Shuttle(string id, int cap, string stat, float fuel)
        : Vehicle(id, cap, stat, fuel) {}

    void display() const override {
        cout << "[Shuttle] ";
        Vehicle::display();
    }
};

class Route {
private:
    string routeID;
    string stops[5];
    int stopCount;
    int avgTimePerStop;

public:
    Route() {}

    Route(string id, string stopList[], int n, int time)
        : routeID(id), stopCount(n), avgTimePerStop(time) {
        for (int i = 0; i < n; i++)
            stops[i] = stopList[i];
    }

    string getRouteID() const { return routeID; }

    void display() const {
        cout << "Route " << routeID << ": ";
        for (int i = 0; i < stopCount; i++) {
            cout << stops[i];
            if (i < stopCount - 1) cout << " -> ";
        }
        cout << " (Avg time/stop: " << avgTimePerStop << " mins)" << endl;
    }
};

class Schedule {
private:
    string vehicleID;
    string routeID;
    string timeSlot;
    bool isPeak;

public:
    Schedule() {}

    Schedule(string vid, string rid, string time, bool peak)
        : vehicleID(vid), routeID(rid), timeSlot(time), isPeak(peak) {}

    string getVehicleID() const { return vehicleID; }
    string getRouteID() const { return routeID; }
    string getTimeSlot() const { return timeSlot; }
    bool getPeak() const { return isPeak; }

    void display() const {
        cout << "Schedule: Vehicle " << vehicleID << " on Route " << routeID
             << " at " << timeSlot << (isPeak ? " [PEAK]" : "") << endl;
    }
};

class StudentRequest {
private:
    string studentID;
    string routeID;
    string timeSlot;

public:
    StudentRequest() {}

    StudentRequest(string sid, string rid, string time)
        : studentID(sid), routeID(rid), timeSlot(time) {}
};

Shuttle vehicles[MaxVehicles];
int vehicleCount = 0;

Route routes[MaxRoutes];
int routeCount = 0;

Schedule schedules[MaxSchedules];
int scheduleCount = 0;

StudentRequest bookings[MaxBookings];
int bookingCount = 0;

int occupancy[MaxVehicles] = {0};
int missedRequests = 0;

void registerVehicle() {
    if (vehicleCount >= MaxVehicles) {
        cout << "Maximum vehicle limit reached.\n";
        return;
    }

    string id;
    int cap;
    float fuel;
    cout << "Enter Vehicle ID: ";
    cin >> id;
    cout << "Enter Capacity: ";
    cin >> cap;
    cout << "Enter Fuel Level (%): ";
    cin >> fuel;

    vehicles[vehicleCount] = Shuttle(id, cap, "Active", fuel);
    vehicleCount++;
    cout << "Vehicle registered.\n";
}

void defineRoute() {
    if (routeCount >= MaxRoutes) {
        cout << "Maximum route limit reached.\n";
        return;
    }

    string id, stops[5];
    int n, time;

    cout << "Enter Route ID: ";
    cin >> id;
    cout << "Enter Number of stops (max 5): ";
    cin >> n;

    for (int i = 0; i < n; i++) {
        cout << "Stop " << i + 1 << ": ";
        cin >> stops[i];
    }

    cout << "Enter average time per stop: ";
    cin >> time;

    routes[routeCount] = Route(id, stops, n, time);
    routeCount++;
    cout << "Route added.\n";
}

void scheduleShuttle() {
    if (scheduleCount >= MaxSchedules) {
        cout << "Maximum schedule limit reached.\n";
        return;
    }

    string vid, rid, time;
    cout << "Enter Vehicle ID: ";
    cin >> vid;
    cout << "Enter Route ID: ";
    cin >> rid;
    cout << "Enter Time Slot (e.g., 08:00): ";
    cin >> time;

    bool isPeak = (time == "08:00" || time == "13:00");

    schedules[scheduleCount] = Schedule(vid, rid, time, isPeak);
    scheduleCount++;
    cout << "Shuttle scheduled.\n";
}

void showRoutes() {
    cout << "\nAvailable Routes:\n";
    for (int i = 0; i < routeCount; i++) {
        routes[i].display();
    }
}

void studentBooking() {
    if (bookingCount >= MaxBookings) {
        cout << "Maximum booking limit reached.\n";
        return;
    }

    string sid, rid, time;
    cout << "Enter Student ID: ";
    cin >> sid;
    cout << "Enter Route ID: ";
    cin >> rid;
    cout << "Enter Time Slot: ";
    cin >> time;

    bool booked = false;

    for (int i = 0; i < scheduleCount; i++) {
        if (schedules[i].getRouteID() == rid && schedules[i].getTimeSlot() == time) {
            for (int j = 0; j < vehicleCount; j++) {
                if (vehicles[j].getId() == schedules[i].getVehicleID() &&
                    vehicles[j].getStatus() == "Active") {
                    if (occupancy[j] < vehicles[j].getCapacity()) {
                        occupancy[j]++;
                        bookings[bookingCount] = StudentRequest(sid, rid, time);
                        bookingCount++;
                        cout << "Booking confirmed on " << vehicles[j].getId() << endl;
                        booked = true;
                        break;
                    }
                }
            }
        }
    }

    if (!booked) {
        cout << "Booking failed. No available seat or shuttle.\n";
        missedRequests++;
    }
}

void simulateHour() {
    cout << "\n--- Simulating Hour ---\n";
    for (int i = 0; i < scheduleCount; i++) {
        cout << "Vehicle " << schedules[i].getVehicleID()
             << " on Route " << schedules[i].getRouteID()
             << " at " << schedules[i].getTimeSlot();

        for (int j = 0; j < vehicleCount; j++) {
            if (vehicles[j].getId() == schedules[i].getVehicleID()) {
                cout << " | Occupancy: " << occupancy[j] << "/" << vehicles[j].getCapacity() << endl;
            }
        }
    }
}

void generateReport() {
    cout << "\n--- Daily Report ---\n";
    cout << "Total Bookings: " << bookingCount << endl;
    cout << "Missed Requests: " << missedRequests << endl;
    for (int i = 0; i < vehicleCount; i++) {
        if (vehicles[i].getStatus() == "Maintenance") {
            cout << "Vehicle " << vehicles[i].getId() << " is under maintenance.\n";
        }
    }
}

int main() {
    int choice;
    system("Color 72");

    do {
        cout << "\n--- Shuttle Simulation System ---\n";
        cout << "1. Register Vehicle\n";
        cout << "2. Define Route\n";
        cout << "3. Schedule Shuttle\n";
        cout << "4. Student Booking\n";
        cout << "5. Show Routes\n";
        cout << "6. Simulate Hour\n";
        cout << "7. Generate Report\n";
        cout << "0. Exit\n";
        cout << "Choice: ";
        cin >> choice;
        system("CLS");

        switch (choice) {
        case 1: registerVehicle(); 
            system("pause");

		system("CLS");

		 break;
        case 2: defineRoute();
		    system("pause");

 system("CLS");
  break;
        case 3: scheduleShuttle(); 
		    system("pause");
system("CLS");
 break;
        case 4: studentBooking(); 
		    system("pause");

		system("CLS");
		 break;
        case 5: showRoutes();     system("pause");
		system("CLS");
	 	break;
        case 6: simulateHour();
		     system("pause");
system("CLS");
 break;
        case 7: generateReport();   
		  system("pause");
        
system("CLS");
 break;
        case 0: cout << "Exiting...\n"; 
		    system("pause");

		system("CLS");
		 break;
        default: cout << "Invalid option.\n";
        }
    } while (choice != 0);

    return 0;
}

