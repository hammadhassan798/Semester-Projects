#include<iostream>
using namespace std;
float priice(string fruit ,string day,int quantity);
main(){
    string fruit,day;
    int quantity;
    float result;
    cout<<"Enter the fruit name : ";
    cin>>fruit;
    cout<<"Enter the day of the week (e.g., MondY ,sunday ): ";
    cin>>day;
    cout<<"Enter the quantity : ";
    cin>>quantity;
    result=priice(fruit,day,quantity);
    cout<<result;
}
float priice(string fruit ,string day,int quantity){
    float bananaprice,appleprice,orangeprice,grapefruitprice,kiwiprice,pineappleprice,grapesprice;
    float total;
    if((day=="Saturday" || day=="Sunday")&&(fruit=="banana")){
        bananaprice=quantity*(2.70);
        total=bananaprice;
    }
  if((day=="Saturday" || day=="Sunday")&&(fruit=="apple")){

   appleprice=(1.25)*quantity;
   total=appleprice;
  }
   if((day=="Saturday" || day=="Sunday")&&(fruit=="orange")){

   orangeprice=(0.90)*quantity;
   total=orangeprice;
  }
   if((day=="Saturday" || day=="Sunday")&&(fruit=="grapefruit")){

   grapefruitprice=(1.60)*quantity;
   total=grapefruitprice;
  }
   if((day=="Saturday" || day=="Sunday")&&(fruit=="kiwi")){

   kiwiprice=(3.00)*quantity;
   total=kiwiprice;

}
 if((day=="Saturday" || day=="Sunday")&&(fruit=="pineapple")){

   pineappleprice=(5.60)*quantity;
   total=pineappleprice;
 }
  if((day=="Saturday" || day=="Sunday")&&(fruit=="grapes")){

   grapesprice=(4.20)*quantity;
   total=grapesprice;
  }
   if((day!="Saturday" && day!="Sunday")&&(fruit=="grapes")){

   grapesprice=(3.85)*quantity;
   total=grapesprice;
  }
   if((day!="Saturday" && day!="Sunday")&&(fruit=="pineapple")){

   pineappleprice=(5.50)*quantity;
   total=pineappleprice;
  }
  if((day!="Saturday" && day!="Sunday")&&(fruit=="kiwi")){

   kiwiprice=(2.70)*quantity;
   total=kiwiprice;
  }
  if((day!="Saturday" && day!="Sunday")&&(fruit=="grapefruit")){
    grapefruitprice=(1.45)*quantity;
   total=grapefruitprice;
  }
  if((day!="Saturday" && day!="Sunday")&&(fruit=="orange")){
    orangeprice=(0.85)*quantity;
   total =orangeprice;
  }

  if((day!="Saturday" && day!="Sunday")&&(fruit=="apple")){

   appleprice=(1.20)*quantity;
   total=appleprice;
  }
  if((day!="Saturday" && day!="Sunday")&&(fruit=="banana")){

   bananaprice=(5.50)*quantity;
   total=bananaprice;
  }
  return total;
}