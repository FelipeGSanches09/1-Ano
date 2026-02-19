#include <stdio.h>
#include <stdlib.h>
int main(int argc, char *argv[]) {
	float a[8],soma;
	int cont,x,y;
	printf("Digite 8 valores: \n");
	for(cont=0;cont<=7;cont++){
		scanf("%f",&a[cont]);
	}
	printf("Digite valor para x entre 0 e 7 beijos\n");
	scanf("%d",&x);
	printf("Digite valor para y entre 0 e 7 diferente de x beijos\n");
	scanf("%d",&y);
	soma= a[x]+a[y];
	printf("A soma: %f\n",soma);
	return 0;
}
