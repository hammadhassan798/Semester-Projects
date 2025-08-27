#include <iostream>
using namespace std;
int flowershop(int redrose,int whiterose,int tulip);    //PROTOTYPE
int main()
  {
     //initilization
	int redroses;
	int whiteroses;
	int tulip;
	cout<<"Enter number of redroses: ";
	cin>>redroses;
	cout<<"Enter number of whiteroses: ";
	cin>>whiteroses;
	cout<<"Enter number of tulip : ";
	cin>>tulip;
	//functioncalling
	flowershop(redroses,whiteroses,tulip);
   }
//definition
      int flowershop(int redrose,int whiterose,int tulip)
   {
	 float totalred;
	float discountred;
        float totalwhite;
	float discountwhite;
        float totaltulip;
	float discounttulip;
	float totaloriginal;
	float totaldisc; 


	totalred=redrose*2;
	discountred=totalred-(0.2*totalred);
	totalwhite=whiterose*4.10;
	discountwhite=totalwhite-(0.2*totalwhite);
	totaltulip=tulip*2.50;
	discounttulip=totaltulip-(0.2*totaltulip);
	totaloriginal=totalred+totalwhite+totaltulip;	
	totaldisc=discountred+discountwhite+discounttulip;


	if(totaloriginal>200)
	{
	 cout <<"Your original price is : "<<totaloriginal<<endl;
	 cout<<"Price after discount : "<<totaldisc;
        }
	
   }



