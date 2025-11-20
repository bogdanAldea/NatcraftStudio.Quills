import { DropdownItem } from "@nat/ui";

export class DropdownHelper {
    public static compare(current: DropdownItem, next: DropdownItem) {
        return current.value === next.value
    }
}