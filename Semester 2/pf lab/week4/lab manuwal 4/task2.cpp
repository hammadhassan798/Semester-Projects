#include <iostream> 
using namespace std;
void measurementfeet(float a);
 main() {
float inch;
cout<<"Enter a measurement in inches:";
cin>>inch;
measurementfeet(inch);
}
void measurementfeet(float a)
{
float result;
result=a*1/12;
cout<< "Equivalent in feet :"<<result;
}