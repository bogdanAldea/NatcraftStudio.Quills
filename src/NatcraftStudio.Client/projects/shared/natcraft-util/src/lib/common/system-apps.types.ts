export class SystemApp {
    private readonly _id: string;
    private readonly _name: string;
    private readonly _logoShort: string;
    private readonly _logoFull: string;

    constructor(id: string, name: string, logoShort: string, logoFull: string) {
        this._id = id;
        this._name = name;
        this._logoShort = logoShort;
        this._logoFull = logoFull;
    }

    get id(): string { return this._id };

    get name(): string { return this._name };

    get logoShort(): string { return this._logoShort };

    get logoFull(): string { return this._logoFull };
}

export class SystemApps {
    public static Anvils: SystemApp = new SystemApp(
        "e9fc771e-0519-4373-a0a8-0f35e7347b7d", 
        "Anvils", 
        "icon-main-menu", 
        "icon-main-menu");

    public static Codex: SystemApp = new SystemApp(
        "0a532c1b-edb5-4cb2-bc47-2b59d64426c3",
        "Codex",
        "icon-codex-logo-short",
        "icon-codex-logo-full1");

    public static Quills: SystemApp = new SystemApp(
        "dfb1d640-0bd7-4b98-b684-c3f8ee517f38", 
        "Quills",
        "icon-quills-logo-short",
        "icon-quills-logo-full1");

    public static All: ReadonlyArray<SystemApp> = [
        this.Anvils, 
        this.Codex, 
        this.Quills
    ];
}

export class SystemAppIds {
    public static AnvilsId = "e9fc771e-0519-4373-a0a8-0f35e7347b7d";
    public static CodexId = "0a532c1b-edb5-4cb2-bc47-2b59d64426c3"
    public static QuillsId = "dfb1d640-0bd7-4b98-b684-c3f8ee517f38";
}

export interface SystemAppConfigData {}

export interface ISystemAppConfigService {
    
}