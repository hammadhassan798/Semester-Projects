def areaOfCountry(name,area):

    value=148940000
    final=(area/value)*100
    return final
name=input("Enter the name of countyr : ")
area=float(input("Enter the area : "))

print(name," is ",areaOfCountry(name,area)," % ")