#include <iostream>
using namespace std;
void change(string entry);//prototye
int main()//void does not work here 
{
	string value;
	cout<<"Enter ture or false:";
	cin>>value;
	change(value);
}
void change(string entry)//headr
 {        //definition
	if(entry=="true")
     {
	cout<<"False";
       }
	if(entry=="false")
    {	
	cout<<"True";
      }
}