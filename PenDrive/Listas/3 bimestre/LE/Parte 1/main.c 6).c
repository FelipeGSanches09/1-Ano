#include <stdio.h>
#include <stdlib.h>
int main(int argc, char *argv[]) {
	int a[10],maior ,menor,cont;
	printf("Digite 10 valores para A: \n");
	for (cont=0; cont <= 9; cont++){
		scanf ("%d",&a[cont]);	
		if(cont<=0){
			menor=a[cont];
		}
		if(maior<a[cont]){
			maior=a[cont];
		}	
		if(menor>a[cont]){
			menor=a[cont];
		}	
	}
	printf("O maior valor que voce  digitou: %d\n",maior);
	printf("O menor valor que voce digitou: %d\n",menor);
	
	return 0;
}
