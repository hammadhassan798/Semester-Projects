#include <iostream>
using namespace std;
int large(int h,int m);    //PROTOTYPE
int main()
{//initialization
	int hour;
	int minute;
	cout<<"Enter a hour: ";
	cin>>hour;
	cout<<"Enter minute: ";
	cin>>minute;
//calling funcion
	large(hour,minute);
}


int large(int h,int m) //definition
{
	if(h*60>m)
	{
	cout<<h;
	}
	if(h*60<m)
	{
	cout<<m;
	}
}