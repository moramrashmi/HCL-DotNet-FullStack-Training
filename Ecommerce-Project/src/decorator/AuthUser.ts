

function log(target:any, propertyKey:string, descriptor:PropertyDescriptor){
    console.log("Method Name", propertyKey);
    
    let originalMethod = descriptor.value;
    descriptor.value=function(...a:any[]){
        console.log("Method started");
        let res=originalMethod(this, a);
    }else{
        console.log("Failed to login");
    }
        console.log("Method completed");

    }
}

export class Employee{
    @log
    login(username: string, password:string){
        console.log("Employee logged in successfully");
    }
}
   