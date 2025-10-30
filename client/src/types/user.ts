export type User = {
    id : string;
    displayName : string;
    email : string;
    token : string;
    imageUrl? : string;
}


export type LoginCreds ={
    email : string;
    password : string;
}



export type REgisterCreds ={
    email : string;
    displayName : string;
    password : string;
}