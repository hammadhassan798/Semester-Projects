#include<iostream>
using namespace std;
string decideactivity(string,string);
main(){
    string temperature,humidity;
    cout<<"Enter  temperature (warm or cold): ";
    cin>>temperature;
    cout<<"Ënter humidity (dry or humid): ";
    cin>>humidity;
    string state;
    state=decideactivity(temperature,humidity);
    cout<<state;
}
string decideactivity(string tem,string hum)
{
    string state="";
    if(tem=="warm" && hum=="dry")
    {
        state="Play tennis";
    }
    else if(tem=="warm"&& hum=="humid")
    {
        state="swim";
    }
    else if(tem=="cold" && hum=="dry")
    {
        state="Play basketball";
    }
    else if(tem=="cold" && hum=="humid")
    {
        state="Watch tv ";
    }
    return "Recomended activity : " + state;
}