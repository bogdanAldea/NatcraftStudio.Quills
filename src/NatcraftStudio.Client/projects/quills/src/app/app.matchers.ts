export class Matcher {
    public static  userMatcher = (u: any, term: string) =>
    (u.name + ' ' + u.email).toLowerCase().includes(term.toLowerCase());
}