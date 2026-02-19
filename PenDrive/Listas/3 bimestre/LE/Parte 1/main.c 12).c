#include <stdio.h>
#include <stdlib.h>
int main(int argc, char *argv[]) {
	int a[10],b[10],c[10],cont;
	printf("Digite 10 valores para A: \n");
	for(cont=0;cont<=9;cont++){
	scanf("%d",&a[cont]);		
	}
		printf("Digite 10 valores para B: \n");
	for(cont=0;cont<=9;cont++){
	scanf("%d",&b[cont]);
	c[cont]=a[cont]+b[cont];	
	}
	printf("valores de C: \n");
	for(cont=0;cont<=9;cont++){
	printf("%d\n",c[cont]);		
	}
	return 0;
}
