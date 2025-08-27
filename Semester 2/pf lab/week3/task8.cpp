#include<iostream>
using namespace std;
main(){
//declaration
float vegprice;
float totalkilogramvegetable;
float vegepriceinrupees;
float fruitpriceinrupees;
float fruitprice;
int totalkilogramfruit;
float totalfruit;
float totalvege;
float totalearning;
//initialization
cout<<"Enter vegetale price per kilogram (in coins):";
cin>>vegprice;
cout<<"Enter fruit price per kilogram (in coin):";
cin>>fruitprice;
cout<<"Enter total kilogram of vegetables :";
cin>>totalkilogramvegetable;
cout<<"Enter total kilogram of fruits:";
cin>>totalkilogramfruit;
//calculation as 1 tupy=1.94coin
vegepriceinrupees=vegprice*(1/1.94);
fruitpriceinrupees=fruitprice*(1/1.94);
totalfruit=totalkilogramfruit*vegepriceinrupees;
totalvege=totalkilogramvegetable*fruitpriceinrupees;
totalearning=totalfruit+totalvege;
//desire output
cout<<"Total earning in rupees (Rps):"<<totalearning; 






}